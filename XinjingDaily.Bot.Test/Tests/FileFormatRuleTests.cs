using XinjingDaily.Bot.Test.Infrastructure;

namespace XinjingDaily.Bot.Test.Tests;

/// <summary>文件格式规则测试（FMT001-FMT006）：命中基线的存量违规放行，其余必须失败。</summary>
public sealed class FileFormatRuleTests
{
    [Fact]
    public void FMT001_EncodingMustBeUtf8WithoutBom() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("FMT001"));

    [Fact]
    public void FMT002_LineEndingsMustBeCrlf() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("FMT002"));

    [Fact]
    public void FMT003_NoTrailingWhitespace() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("FMT003"));

    [Fact]
    public void FMT004_IndentByFourSpacesWithoutTab() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("FMT004"));

    [Fact]
    public void FMT005_NoMoreThanTwoBlankLines() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("FMT005"));

    [Fact]
    public void FMT006_LineLengthAtMost200() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("FMT006"));
}
