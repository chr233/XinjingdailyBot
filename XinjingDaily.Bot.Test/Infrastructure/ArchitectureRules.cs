namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 分层依赖规则（ARC001-ARC008）：基于 csproj 的 ProjectReference / PackageReference 判断依赖方向是否越界。
/// </summary>
public static class ArchitectureRules
{
    private const string RootNamespace = "XinjingDaily.Bot";

    /// <summary>ARC001：任何项目不得引用 Interface 层（接口已下沉到 Infrastructure.Plugins）。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> InterfaceLayerDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects)
        {
            foreach (var reference in project.ProjectReferences)
            {
                if (!IsInterfaceProject(reference.Name))
                {
                    continue;
                }

                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC001",
                    $"项目 {project.Name} 引用了已废弃的 Interface 层 {reference.Name}",
                    "把接口下沉到 Infrastructure / Infrastructure.Plugins，并删除该 ProjectReference"));
            }
        }

        return violations;
    }

    /// <summary>ARC002：Data 层不得反向引用上层或兄弟基础设施。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> DataLayerDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects.Where(item => item.Name.EndsWith(".Data", StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var reference in project.ProjectReferences)
            {
                if (!IsUpperLayer(reference.Name) && !reference.Name.EndsWith(".Caching", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC002",
                    $"数据层 {project.Name} 越界引用 {reference.Name}",
                    "数据层只依赖 Logging 与 Infrastructure，反向依赖请改为事件或接口回调"));
            }
        }

        return violations;
    }

    /// <summary>ARC003：Caching 层不得反向引用上层或 Data 兄弟层。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> CachingLayerDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects.Where(item => item.Name.EndsWith(".Caching", StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var reference in project.ProjectReferences)
            {
                if (!IsUpperLayer(reference.Name) && !reference.Name.EndsWith(".Data", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC003",
                    $"缓存层 {project.Name} 越界引用 {reference.Name}",
                    "缓存层只依赖 Logging 与 Infrastructure，需要数据请注入接口而不是引用 Data 项目"));
            }
        }

        return violations;
    }

    /// <summary>ARC004：Infrastructure 核心项目必须零项目引用。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> InfrastructureCoreDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects.Where(item => string.Equals(item.Name, RootNamespace + ".Infrastructure", StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var reference in project.ProjectReferences)
            {
                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC004",
                    $"Infrastructure 核心项目引用了 {reference.Name}，破坏内核零依赖约定",
                    "把被依赖的抽象移入 Infrastructure，其余实现放到外层项目"));
            }
        }

        return violations;
    }

    /// <summary>ARC005：Feature 项目之间不得互相引用。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> FeatureCrossDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects.Where(item => item.Name.Contains(".Feature.", StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var reference in project.ProjectReferences)
            {
                if (!reference.Name.Contains(".Feature.", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC005",
                    $"功能模块 {project.Name} 直接引用了另一个功能模块 {reference.Name}",
                    "把共享契约下沉到 Infrastructure，功能模块之间通过消息或接口协作"));
            }
        }

        return violations;
    }

    /// <summary>ARC006：测试项目不得依赖任何项目（保持与被测代码解耦）。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> TestProjectDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects.Where(item => item.IsTestProject))
        {
            foreach (var reference in project.ProjectReferences)
            {
                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC006",
                    $"测试项目引用了 {reference.Name}，代码样式测试应只做源码分析",
                    "删除 ProjectReference，规则改为基于 Roslyn 语法树与 csproj 解析"));
            }
        }

        return violations;
    }

    /// <summary>ARC007：PackageReference 不得内联版本号，版本统一由 Directory.Packages.props 管理。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> CentralPackageVersion()
    {
        var violations = new List<Violation>();
        var centralFile = Path.Combine(RepoLayout.Root, "Directory.Packages.props");
        if (!File.Exists(centralFile))
        {
            violations.Add(new Violation
            {
                RuleId = "ARC007",
                FilePath = "Directory.Packages.props",
                Line = 1,
                Snippet = string.Empty,
                Message = "缺少 Directory.Packages.props，无法集中管理包版本",
                Suggestion = "在仓库根目录补回 Directory.Packages.props 并开启 ManagePackageVersionsCentrally",
            });
            return violations;
        }

        foreach (var project in ProjectGraph.Projects)
        {
            foreach (var package in project.PackageReferences.Where(item => !string.IsNullOrWhiteSpace(item.Version)))
            {
                violations.Add(Create(
                    project,
                    package.Line,
                    "ARC007",
                    $"PackageReference {package.Id} 内联了版本号 {package.Version}",
                    "删除 Version，改为在 Directory.Packages.props 的 PackageVersion 中统一管理"));
            }
        }

        return violations;
    }

    /// <summary>ARC008：System 模块之间不得互相引用。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> SystemModuleDependency()
    {
        var violations = new List<Violation>();
        foreach (var project in ProjectGraph.Projects.Where(item => item.Name.Contains(".System.", StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var reference in project.ProjectReferences)
            {
                if (!reference.Name.Contains(".System.", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                violations.Add(Create(
                    project,
                    reference.Line,
                    "ARC008",
                    $"系统模块 {project.Name} 直接引用了另一个系统模块 {reference.Name}",
                    "把共享抽象下沉到 Infrastructure，系统模块之间通过插件接口或消息协作"));
            }
        }

        return violations;
    }

    private static Violation Create(ProjectInfo project, int line, string ruleId, string message, string suggestion)
        => new()
        {
            RuleId = ruleId,
            FilePath = project.RelativePath,
            Line = line,
            Snippet = ProjectGraph.LineText(project, line),
            Message = message,
            Suggestion = suggestion,
        };

    private static bool IsInterfaceProject(string projectName)
        => projectName.EndsWith(".Interface", StringComparison.OrdinalIgnoreCase)
            || projectName.Contains(".Interface.", StringComparison.OrdinalIgnoreCase);

    private static bool IsUpperLayer(string projectName)
        => projectName.Contains(".System.", StringComparison.OrdinalIgnoreCase)
            || projectName.EndsWith(".System", StringComparison.OrdinalIgnoreCase)
            || projectName.Contains(".Feature.", StringComparison.OrdinalIgnoreCase)
            || projectName.EndsWith(".App", StringComparison.OrdinalIgnoreCase);
}
