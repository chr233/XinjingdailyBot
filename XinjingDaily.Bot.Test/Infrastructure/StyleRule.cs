namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 一条样式规则的定义：编号 + 含义 + 违规收集器。
/// 新增规则时只需要「实现收集器 → 注册到 <see cref="RuleCatalog"/> → 增加 [Fact]」。
/// </summary>
/// <param name="Id">规则编号，例如 <c>FMT001</c>。</param>
/// <param name="Title">规则含义。</param>
/// <param name="Collect">违规收集器，内部必须使用缓存的语法索引。</param>
public sealed record StyleRule(string Id, string Title, Func<IReadOnlyList<Violation>> Collect)
{
    /// <summary>用于报表展示的名称。</summary>
    public string DisplayName => string.Concat(Id, " ", Title);
}
