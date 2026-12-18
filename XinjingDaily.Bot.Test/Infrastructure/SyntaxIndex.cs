using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// Roslyn 语法索引：全仓源文件只解析一次，所有规则测试复用同一份结果。
/// </summary>
public static class SyntaxIndex
{
    private static readonly CSharpParseOptions _parseOptions = new(
        LanguageVersion.Preview,
        DocumentationMode.Parse,
        SourceCodeKind.Regular);

    private static readonly Lazy<IReadOnlyList<SourceFile>> _filesLazy =
        new(LoadAll, LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly Lazy<IReadOnlyDictionary<string, SourceFile>> _byPathLazy =
        new(BuildIndex, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>格式检查使用的无 BOM UTF-8 编码。</summary>
    public static Encoding Utf8WithoutBom { get; } = new UTF8Encoding(false);

    /// <summary>全仓源文件解析结果（路径已排序）。</summary>
    public static IReadOnlyList<SourceFile> Files => _filesLazy.Value;

    /// <summary>按绝对路径查询已解析的文件。</summary>
    /// <param name="absolutePath">文件绝对路径。</param>
    /// <returns>解析结果；未在索引中时抛出异常。</returns>
    public static SourceFile Get(string absolutePath)
    {
        if (_byPathLazy.Value.TryGetValue(Path.GetFullPath(absolutePath), out var file))
        {
            return file;
        }

        throw new InvalidOperationException($"文件不在语法索引中：{absolutePath}");
    }

    private static IReadOnlyDictionary<string, SourceFile> BuildIndex()
    {
        var index = new Dictionary<string, SourceFile>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in Files)
        {
            index[file.AbsolutePath] = file;
        }

        return index;
    }

    private static IReadOnlyList<SourceFile> LoadAll()
    {
        var files = new List<SourceFile>(RepoLayout.SourceFiles.Count);
        foreach (var path in RepoLayout.SourceFiles)
        {
            files.Add(Load(path));
        }

        return files;
    }

    private static SourceFile Load(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var text = DecodeWithoutBom(bytes);
        var tree = CSharpSyntaxTree.ParseText(text, _parseOptions, path, Utf8WithoutBom);
        var unit = tree.GetCompilationUnitRoot();
        return new SourceFile
        {
            AbsolutePath = path,
            RelativePath = RepoLayout.ToRelative(path),
            RawBytes = bytes,
            Text = text,
            Lines = SourceFile.SplitLines(text),
            Unit = unit,
            LiteralInteriorLines = CollectLiteralInteriorLines(unit),
        };
    }

    private static string DecodeWithoutBom(byte[] bytes)
    {
        var offset = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? 3 : 0;
        return Utf8WithoutBom.GetString(bytes, offset, bytes.Length - offset);
    }

    private static IReadOnlySet<int> CollectLiteralInteriorLines(CompilationUnitSyntax unit)
    {
        var lines = new HashSet<int>();
        foreach (var token in unit.DescendantTokens())
        {
            if (!IsMultilineLiteralToken(token))
            {
                continue;
            }

            var span = token.GetLocation().GetLineSpan();
            var firstLine = span.StartLinePosition.Line;
            var lastLine = span.EndLinePosition.Line;
            for (var line = firstLine + 2; line <= lastLine + 1; line++)
            {
                lines.Add(line);
            }
        }

        return lines;
    }

    private static bool IsMultilineLiteralToken(SyntaxToken token)
    {
        var isCandidate = token.IsKind(SyntaxKind.StringLiteralToken)
            || token.IsKind(SyntaxKind.MultiLineRawStringLiteralToken)
            || token.IsKind(SyntaxKind.InterpolatedStringTextToken);
        if (!isCandidate)
        {
            return false;
        }

        var location = token.GetLocation();
        return location.GetLineSpan().StartLinePosition.Line != location.GetLineSpan().EndLinePosition.Line;
    }
}
