using XinjingDaily.Bot.Test.Infrastructure;

namespace XinjingDaily.Bot.Test.Tests;

/// <summary>文件布局规则测试（LAY001）：文件名必须与文件内首个类型名一致。</summary>
public sealed class LayoutRuleTests
{
    [Fact]
    public void LAY001_FileNameMatchesPrimaryType() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("LAY001"));

    [Fact]
    public void Smoke_SourceFilesAndBaselineAreAvailable()
    {
        Assert.NotEmpty(RepoLayout.SourceFiles);
        Assert.NotEmpty(ProjectGraph.Projects);
        Assert.True(File.Exists(StyleBaseline.BaselinePath), $"基线文件缺失：{StyleBaseline.BaselinePath}");
    }
}
