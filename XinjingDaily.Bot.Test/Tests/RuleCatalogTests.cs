using XinjingDaily.Bot.Test.Infrastructure;

namespace XinjingDaily.Bot.Test.Tests;

/// <summary>规则总表自检：编号唯一、格式合法、每个规则都能正常收集违规。</summary>
public sealed class RuleCatalogTests
{
    private static readonly string[] _allowedPrefixes = ["FMT", "SYN", "ARC", "LAY"];

    [Fact]
    public void Catalog_RuleIdsAreUniqueAndWellFormed()
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var rule in RuleCatalog.All)
        {
            Assert.True(ids.Add(rule.Id), $"规则编号重复：{rule.Id}");
            Assert.Equal(7, rule.Id.Length);
            Assert.Contains(rule.Id[..3], _allowedPrefixes, StringComparer.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(rule.Title), $"规则 {rule.Id} 缺少标题");
        }
    }

    [Fact]
    public void Catalog_CoversAllSpecifiedRules()
    {
        Assert.Equal(24, RuleCatalog.All.Count);
        foreach (var expected in new[]
        {
            "FMT001", "FMT002", "FMT003", "FMT004", "FMT005", "FMT006",
            "SYN001", "SYN002", "SYN003", "SYN004", "SYN005", "SYN006", "SYN007", "SYN008", "SYN009",
            "ARC001", "ARC002", "ARC003", "ARC004", "ARC005", "ARC006", "ARC007", "ARC008",
            "LAY001",
        })
        {
            Assert.Contains(RuleCatalog.All, rule => string.Equals(rule.Id, expected, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Catalog_CollectorNeverReturnsNull()
    {
        foreach (var rule in RuleCatalog.All)
        {
            Assert.NotNull(rule.Collect());
        }
    }
}
