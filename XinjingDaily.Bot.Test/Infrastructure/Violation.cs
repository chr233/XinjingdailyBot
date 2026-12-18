using System.Globalization;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 一条代码样式违规记录，包含失败信息所需的全部要素（规则ID / 相对路径 / 行号 / 片段 / 建议）。
/// </summary>
public sealed record Violation
{
    /// <summary>规则编号，例如 <c>FMT001</c>。</summary>
    public required string RuleId { get; init; }

    /// <summary>仓库相对路径，反斜杠分隔。</summary>
    public required string FilePath { get; init; }

    /// <summary>行号（从 1 开始；取不到时为 <see langword="null"/>）。</summary>
    public int? Line { get; init; }

    /// <summary>触发违规的源码片段。</summary>
    public string Snippet { get; init; } = string.Empty;

    /// <summary>违规说明。</summary>
    public required string Message { get; init; }

    /// <summary>一句话修复建议。</summary>
    public required string Suggestion { get; init; }

    /// <summary>基线匹配键：<c>相对路径|规则ID</c>。</summary>
    public string BaselineKey => string.Concat(FilePath, "|", RuleId);

    /// <summary>渲染成便于阅读的多行错误描述。</summary>
    public string ToDisplayString()
    {
        var lineText = Line.HasValue ? Line.Value.ToString(CultureInfo.InvariantCulture) : "-";
        var snippet = Snippet.Length > 160 ? string.Concat(Snippet[..160], "...") : Snippet;
        var safeSnippet = snippet.Replace("\t", "\\t", StringComparison.Ordinal);
        return string.Concat(
            "  [", RuleId, "] ", FilePath, ":", lineText, Environment.NewLine,
            "    说明: ", Message, Environment.NewLine,
            "    片段: ", safeSnippet, Environment.NewLine,
            "    建议: ", Suggestion);
    }
}
