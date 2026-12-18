using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 单个源文件的解析结果：原始字节、文本、行切片与语法树，一次解析全局复用。
/// </summary>
public sealed record SourceFile
{
    /// <summary>文件绝对路径。</summary>
    public required string AbsolutePath { get; init; }

    /// <summary>仓库相对路径（反斜杠分隔）。</summary>
    public required string RelativePath { get; init; }

    /// <summary>文件原始字节，用于 BOM / 编码校验。</summary>
    public required byte[] RawBytes { get; init; }

    /// <summary>去掉 BOM 后的完整文本。</summary>
    public required string Text { get; init; }

    /// <summary>按换行切分后的行内容（不含换行符，已去掉末尾换行产生的空行）。</summary>
    public required IReadOnlyList<string> Lines { get; init; }

    /// <summary>语法树根节点。</summary>
    public required CompilationUnitSyntax Unit { get; init; }

    /// <summary>处于多行字符串字面量内部的行号（从 1 开始），这些行的缩进/行尾/长度检查一律跳过。</summary>
    public required IReadOnlySet<int> LiteralInteriorLines { get; init; }

    /// <summary>判断指定行是否位于多行字符串字面量内部。</summary>
    /// <param name="lineNumber">行号，从 1 开始。</param>
    /// <returns>位于字符串内部时为 <see langword="true"/>。</returns>
    public bool IsInsideMultilineLiteral(int lineNumber) => LiteralInteriorLines.Contains(lineNumber);

    /// <summary>取得指定行的原始文本。</summary>
    /// <param name="lineNumber">行号，从 1 开始。</param>
    /// <returns>该行文本，越界时返回空串。</returns>
    public string LineText(int lineNumber) => lineNumber >= 1 && lineNumber <= Lines.Count ? Lines[lineNumber - 1] : string.Empty;

    /// <summary>取得指定行的去空白片段。</summary>
    /// <param name="lineNumber">行号，从 1 开始。</param>
    /// <returns>去掉首尾空白后的片段。</returns>
    public string Snippet(int lineNumber) => LineText(lineNumber).Trim();

    /// <summary>基于语法节点构造一条违规记录。</summary>
    /// <param name="ruleId">规则编号。</param>
    /// <param name="node">命中的语法节点。</param>
    /// <param name="message">违规说明。</param>
    /// <param name="suggestion">修复建议。</param>
    /// <returns>违规记录。</returns>
    public Violation CreateViolation(string ruleId, SyntaxNode node, string message, string suggestion)
    {
        var lineNumber = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
        return CreateViolation(ruleId, lineNumber, message, suggestion);
    }

    /// <summary>基于行号构造一条违规记录。</summary>
    /// <param name="ruleId">规则编号。</param>
    /// <param name="lineNumber">行号，从 1 开始。</param>
    /// <param name="message">违规说明。</param>
    /// <param name="suggestion">修复建议。</param>
    /// <returns>违规记录。</returns>
    public Violation CreateViolation(string ruleId, int lineNumber, string message, string suggestion)
        => new()
        {
            RuleId = ruleId,
            FilePath = RelativePath,
            Line = lineNumber,
            Snippet = Snippet(lineNumber),
            Message = message,
            Suggestion = suggestion,
        };

    /// <summary>按 <c>\n</c> 切分文本并去掉行尾 <c>\r</c>。</summary>
    /// <param name="text">文件文本。</param>
    /// <returns>行内容列表。</returns>
    public static IReadOnlyList<string> SplitLines(string text)
    {
        var segments = text.Split('\n');
        var lines = new List<string>(segments.Length);
        foreach (var segment in segments)
        {
            lines.Add(segment.EndsWith('\r') ? segment[..^1] : segment);
        }

        if (lines.Count > 0 && lines[^1].Length == 0)
        {
            lines.RemoveAt(lines.Count - 1);
        }

        return lines;
    }
}
