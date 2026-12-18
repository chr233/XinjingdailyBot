using XinjingDaily.Bot.Test.Infrastructure;

namespace XinjingDaily.Bot.Test.Tests;

/// <summary>分层依赖规则测试（ARC001-ARC008）：基于 csproj 解析，命中基线的存量违规放行。</summary>
public sealed class ArchitectureRuleTests
{
    [Fact]
    public void ARC001_NoInterfaceLayerReference() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC001"));

    [Fact]
    public void ARC002_DataLayerDependsDownwardsOnly() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC002"));

    [Fact]
    public void ARC003_CachingLayerDependsDownwardsOnly() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC003"));

    [Fact]
    public void ARC004_InfrastructureHasNoProjectReference() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC004"));

    [Fact]
    public void ARC005_FeatureModulesAreIndependent() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC005"));

    [Fact]
    public void ARC006_TestProjectHasNoProjectReference() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC006"));

    [Fact]
    public void ARC007_PackageVersionsAreCentralized() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC007"));

    [Fact]
    public void ARC008_SystemModulesAreIndependent() => StyleBaseline.AssertNoNewViolation(RuleCatalog.Get("ARC008"));
}
