using System.Collections.Concurrent;
using System.Xml;
using System.Xml.Linq;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// csproj 解析与项目引用图。
/// </summary>
public static class ProjectGraph
{
    private static readonly Lazy<IReadOnlyList<ProjectInfo>> _projectsLazy =
        new(Load, LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly Lazy<IReadOnlyDictionary<string, ProjectInfo>> _byNameLazy =
        new(BuildNameIndex, LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly ConcurrentDictionary<string, string[]> _lineCache = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>全部项目（按路径排序）。</summary>
    public static IReadOnlyList<ProjectInfo> Projects => _projectsLazy.Value;

    /// <summary>按项目名索引。</summary>
    public static IReadOnlyDictionary<string, ProjectInfo> ByName => _byNameLazy.Value;

    /// <summary>全部项目名。</summary>
    public static IReadOnlyList<string> Names => Projects.Select(project => project.Name).ToList();

    /// <summary>取 csproj 指定行的文本，用于失败信息里的源码片段。</summary>
    /// <param name="project">目标项目。</param>
    /// <param name="line">行号，从 1 开始。</param>
    /// <returns>去掉首尾空白的行文本。</returns>
    public static string LineText(ProjectInfo project, int line)
    {
        if (line < 1)
        {
            return string.Empty;
        }

        var cache = _lineCache;
        if (!cache.TryGetValue(project.AbsolutePath, out var lines))
        {
            lines = File.ReadAllLines(project.AbsolutePath);
            cache[project.AbsolutePath] = lines;
        }

        return line <= lines.Length ? lines[line - 1].Trim() : string.Empty;
    }

    private static IReadOnlyDictionary<string, ProjectInfo> BuildNameIndex()
    {
        var index = new Dictionary<string, ProjectInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var project in Projects)
        {
            index[project.Name] = project;
        }

        return index;
    }

    private static IReadOnlyList<ProjectInfo> Load()
    {
        var projects = new List<ProjectInfo>(RepoLayout.ProjectFiles.Count);
        foreach (var path in RepoLayout.ProjectFiles)
        {
            projects.Add(LoadOne(path));
        }

        return projects;
    }

    private static ProjectInfo LoadOne(string path)
    {
        var document = XDocument.Load(path, LoadOptions.SetLineInfo);
        var directory = Path.GetDirectoryName(path) ?? RepoLayout.Root;

        var projectReferences = new List<ProjectReferenceInfo>();
        var packageReferences = new List<PackageReferenceInfo>();
        foreach (var element in document.Descendants())
        {
            if (element.Name.LocalName == "ProjectReference")
            {
                var include = element.Attribute("Include")?.Value;
                if (string.IsNullOrWhiteSpace(include))
                {
                    continue;
                }

                var full = Path.GetFullPath(Path.Combine(directory, include.Replace('\\', Path.DirectorySeparatorChar)));
                projectReferences.Add(new ProjectReferenceInfo(Path.GetFileNameWithoutExtension(full), LineOf(element)));
            }
            else if (element.Name.LocalName == "PackageReference")
            {
                var id = element.Attribute("Include")?.Value ?? element.Attribute("Update")?.Value;
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                var version = element.Attribute("Version")?.Value
                    ?? element.Elements().FirstOrDefault(child => child.Name.LocalName == "Version")?.Value;
                packageReferences.Add(new PackageReferenceInfo(id, version, LineOf(element)));
            }
        }

        return new ProjectInfo
        {
            Name = Path.GetFileNameWithoutExtension(path),
            RelativePath = RepoLayout.ToRelative(path),
            AbsolutePath = path,
            ProjectReferences = projectReferences,
            PackageReferences = packageReferences,
        };
    }

    private static int LineOf(XElement element) => element is IXmlLineInfo info && info.HasLineInfo() ? info.LineNumber : 0;
}
