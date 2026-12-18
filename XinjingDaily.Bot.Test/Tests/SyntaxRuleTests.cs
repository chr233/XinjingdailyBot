using XinjingDaily.Bot.Test.Infrastructure;

namespace XinjingDaily.Bot.Test.Tests;

/// <summary>语法层规则测试（SYN001-SYN009）：基于 Roslyn 语法树，命中基线的存量违规放行。</summary>
public sealed class SyntaxRuleTests
{
    [Fact]
    public void SYN001_UsingDirectivesSorted() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN001"));

    [Fact]
    public void SYN002_InterfaceNameStartsWithI() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN002"));

    [Fact]
    public void SYN003_TypeNamesArePascalCase() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN003"));

    [Fact]
    public void SYN004_PrivateFieldsUseUnderscoreCamelCase() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN004"));

    [Fact]
    public void SYN005_NoRegionDirective() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN005"));

    [Fact]
    public void SYN006_NoBlockingAsyncCall() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN006"));

    [Fact]
    public void SYN007_NoAsyncVoid() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN007"));

    [Fact]
    public void SYN008_AwaitableMethodEndsWithAsync() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN008"));

    [Fact]
    public void SYN009_CancellationTokenParameterNaming() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("SYN009"));
}
