namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 规则总表：所有可执行的代码样式规则在此登记。
/// 新增规则的固定流程：①在对应 *Rules 类里实现一个返回 <see cref="Violation"/> 集合的收集器；
/// ②在 <see cref="All"/> 中登记编号与标题；③在 Tests 目录补一个 <c>[Fact]</c> 调用
/// <see cref="StyleBaseline.AssertNoNewViolation(StyleRule)"/>；④把存量违规写进 CodeStyle.baseline.txt。
/// </summary>
public static class RuleCatalog
{
    /// <summary>全部已登记的规则，顺序即报告顺序。</summary>
    public static IReadOnlyList<StyleRule> All { get; } =
    [
        new("FMT001", "文件编码必须为 UTF-8 且无 BOM", FileFormatRules.Utf8WithoutBom),
        new("FMT002", "*.cs 换行符必须为 CRLF", FileFormatRules.CrlfLineEndings),
        new("FMT003", "禁止行尾空白", FileFormatRules.NoTrailingWhitespace),
        new("FMT004", "行首缩进使用 4 空格，禁止 Tab", FileFormatRules.Indentation),
        new("FMT005", "禁止连续 3 行及以上空行", FileFormatRules.NoConsecutiveBlankLines),
        new("FMT006", "单行不超过 200 字符", FileFormatRules.MaxLineLengthRule),
        new("SYN001", "using 指令按字母升序排列", SyntaxRules.UsingOrder),
        new("SYN002", "接口名以 I 加大写字母开头", SyntaxRules.InterfaceNaming),
        new("SYN003", "类型名为帕斯卡拼写", SyntaxRules.TypeNaming),
        new("SYN004", "私有字段使用 _camelCase 命名", SyntaxRules.PrivateFieldNaming),
        new("SYN005", "禁止 #region 折叠代码（BAN001）", SyntaxRules.NoRegionDirective),
        new("SYN006", "禁止阻塞式等待异步结果（BAN002）", SyntaxRules.NoBlockingCall),
        new("SYN007", "禁止 async void（BAN003）", SyntaxRules.NoAsyncVoid),
        new("SYN008", "返回 Task 的方法名以 Async 结尾（BAN004）", SyntaxRules.AsyncSuffix),
        new("SYN009", "CancellationToken 参数名不得使用缩写（BAN005）", SyntaxRules.CancellationTokenNaming),
        new("ARC001", "禁止引用 Interface 层", ArchitectureRules.InterfaceLayerDependency),
        new("ARC002", "Data 层不得反向依赖上层", ArchitectureRules.DataLayerDependency),
        new("ARC003", "Caching 层不得反向依赖上层", ArchitectureRules.CachingLayerDependency),
        new("ARC004", "Infrastructure 核心零项目引用", ArchitectureRules.InfrastructureCoreDependency),
        new("ARC005", "Feature 模块之间不得互相引用", ArchitectureRules.FeatureCrossDependency),
        new("ARC006", "测试项目不得依赖任何项目", ArchitectureRules.TestProjectDependency),
        new("ARC007", "PackageReference 不得内联版本号（CPM）", ArchitectureRules.CentralPackageVersion),
        new("ARC008", "System 模块之间不得互相引用", ArchitectureRules.SystemModuleDependency),
        new("LAY001", "文件名与主类型名一致", LayoutRules.FileNameMatchesPrimaryType),
    ];

    /// <summary>按编号取规则。</summary>
    /// <param name="ruleId">规则编号。</param>
    /// <returns>匹配的规则；不存在时抛出异常。</returns>
    public static StyleRule Get(string ruleId)
    {
        foreach (var rule in All)
        {
            if (string.Equals(rule.Id, ruleId, StringComparison.Ordinal))
            {
                return rule;
            }
        }

        throw new InvalidOperationException($"规则未登记：{ruleId}");
    }

    /// <summary>统计各规则的当前存量违规数（不受基线影响，用于报告）。</summary>
    /// <returns>规则编号与存量违规数的有序列表。</returns>
    public static IReadOnlyList<RuleViolationCount> CountExistingViolations()
    {
        var result = new List<RuleViolationCount>(All.Count);
        foreach (var rule in All)
        {
            result.Add(new RuleViolationCount(rule.Id, rule.Title, rule.Collect().Count));
        }

        return result;
    }
}
