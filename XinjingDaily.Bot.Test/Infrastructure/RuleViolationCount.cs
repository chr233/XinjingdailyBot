namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 单条规则的存量违规统计结果。
/// </summary>
/// <param name="RuleId">规则编号。</param>
/// <param name="Title">规则标题。</param>
/// <param name="Count">当前存量违规数。</param>
public sealed record RuleViolationCount(string RuleId, string Title, int Count);
