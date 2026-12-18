using System.Reflection;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 仓库根目录定位与源文件枚举。
/// 根目录优先取自 csproj 注入的 AssemblyMetadata（RepositoryRoot），
/// 取不到时从程序集输出目录逐级向上查找解决方案文件，两条路径都失败直接抛异常。
/// </summary>
public static class RepoLayout
{
    /// <summary>解决方案文件名，向上查找时作为仓库根标志。</summary>
    public const string SolutionFileName = "Xjb.Bot.slnx";

    private const string MetadataKey = "RepositoryRoot";
    private const int MaxSearchDepth = 32;

    private static readonly Lazy<string> _rootLazy = new(ResolveRoot, LazyThreadSafetyMode.ExecutionAndPublication);
    private static readonly Lazy<IReadOnlyList<string>> _sourceFilesLazy = new(() => EnumerateFiles(".cs"), LazyThreadSafetyMode.ExecutionAndPublication);
    private static readonly Lazy<IReadOnlyList<string>> _projectFilesLazy = new(() => EnumerateFiles(".csproj"), LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly HashSet<string> _excludedDirectories = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin",
        "obj",
        ".git",
        ".vs",
        ".idea",
        ".svn",
        "node_modules",
        "output",
        "TestResults",
        "packages",
    };

    /// <summary>仓库根目录绝对路径。</summary>
    public static string Root => _rootLazy.Value;

    /// <summary>仓库内全部 C# 源文件绝对路径（已排除 bin / obj 等目录）。</summary>
    public static IReadOnlyList<string> SourceFiles => _sourceFilesLazy.Value;

    /// <summary>仓库内全部 csproj 绝对路径。</summary>
    public static IReadOnlyList<string> ProjectFiles => _projectFilesLazy.Value;

    /// <summary>把绝对路径转换为仓库相对路径，统一使用反斜杠分隔。</summary>
    /// <param name="absolutePath">绝对路径。</param>
    /// <returns>仓库相对路径。</returns>
    public static string ToRelative(string absolutePath)
    {
        var relative = Path.GetRelativePath(Root, absolutePath);
        return relative.Replace('/', '\\');
    }

    private static string ResolveRoot()
    {
        var metadataValue = ReadMetadata();
        if (!string.IsNullOrWhiteSpace(metadataValue))
        {
            var metadataRoot = Path.GetFullPath(metadataValue);
            if (File.Exists(Path.Combine(metadataRoot, SolutionFileName)))
            {
                return metadataRoot;
            }

            var fromMetadata = SearchUpwards(metadataRoot);
            if (fromMetadata is not null)
            {
                return fromMetadata;
            }

            throw new InvalidOperationException(
                $"AssemblyMetadata \"{MetadataKey}\" 指向的路径不是仓库根目录：{metadataRoot}（未找到 {SolutionFileName}）");
        }

        var fromBaseDirectory = SearchUpwards(AppContext.BaseDirectory);
        if (fromBaseDirectory is not null)
        {
            return fromBaseDirectory;
        }

        throw new InvalidOperationException(
            $"无法定位仓库根目录：AssemblyMetadata \"{MetadataKey}\" 缺失，且从 {AppContext.BaseDirectory} 逐级向上未找到 {SolutionFileName}");
    }

    private static string? ReadMetadata()
    {
        var assembly = typeof(RepoLayout).Assembly;
        foreach (var attribute in assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
        {
            if (string.Equals(attribute.Key, MetadataKey, StringComparison.Ordinal))
            {
                return attribute.Value;
            }
        }

        return null;
    }

    private static string? SearchUpwards(string startDirectory)
    {
        var directory = new DirectoryInfo(startDirectory);
        for (var depth = 0; depth < MaxSearchDepth && directory is not null; depth++)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }

    private static IReadOnlyList<string> EnumerateFiles(string extension)
    {
        var results = new List<string>();
        Collect(new DirectoryInfo(Root), extension, results);
        results.Sort(StringComparer.OrdinalIgnoreCase);
        return results;
    }

    private static void Collect(DirectoryInfo directory, string extension, List<string> results)
    {
        foreach (var file in directory.EnumerateFiles())
        {
            if (string.Equals(file.Extension, extension, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(file.FullName);
            }
        }

        foreach (var child in directory.EnumerateDirectories())
        {
            if (_excludedDirectories.Contains(child.Name))
            {
                continue;
            }

            Collect(child, extension, results);
        }
    }
}
