using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 语法层规则（SYN001-SYN009）：基于 Roslyn 语法树判断 using 排序、命名、命名空间写法与异步用法。
/// </summary>
public static class SyntaxRules
{
    private static readonly string[] _pascalCaseExceptions = ["iOS", "IOs"];

    /// <summary>SYN001：using 指令必须按 ordinal 升序排列。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> UsingOrder()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            var previous = string.Empty;
            var reported = false;
            foreach (var directive in file.Unit.Usings)
            {
                var name = directive.Name?.ToString() ?? string.Empty;
                if (!reported && string.Compare(previous, name, StringComparison.Ordinal) > 0)
                {
                    reported = true;
                    violations.Add(file.CreateViolation(
                        "SYN001",
                        directive,
                        $"using 顺序错误：\"{name}\" 排在 \"{previous}\" 之后，未按字母升序",
                        "按 ordinal 升序重排 using 指令，并把不通用的命名空间排在上面"));
                }

                previous = name;
            }
        }

        return violations;
    }

    /// <summary>SYN002：接口名必须以 I 加大写字母开头。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> InterfaceNaming()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var declaration in file.Unit.DescendantNodes().OfType<InterfaceDeclarationSyntax>())
            {
                var name = declaration.Identifier.ValueText;
                if (name.Length > 1 && name[0] == 'I' && char.IsUpper(name[1]))
                {
                    continue;
                }

                violations.Add(file.CreateViolation(
                    "SYN002",
                    declaration.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                    $"接口名 \"{name}\" 不符合 I + 帕斯卡命名约定",
                    "把接口名改为以 I 加大写字母开头的帕斯卡拼写（如 IXxxService）"));
            }
        }

        return violations;
    }

    /// <summary>SYN003：类 / 结构 / 接口 / 枚举 / 委托名必须为帕斯卡拼写。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> TypeNaming()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var declaration in file.Unit.DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                AddTypeNamingViolation(file, violations, declaration.Identifier, declaration.Kind().ToString());
            }

            foreach (var declaration in file.Unit.DescendantNodes().OfType<DelegateDeclarationSyntax>())
            {
                AddTypeNamingViolation(file, violations, declaration.Identifier, "委托");
            }
        }

        return violations;
    }

    /// <summary>SYN004：私有实例字段与私有静态字段必须使用 _camelCase 命名。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> PrivateFieldNaming()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var declaration in file.Unit.DescendantNodes().OfType<FieldDeclarationSyntax>())
            {
                if (!declaration.Modifiers.Any(SyntaxKind.PrivateKeyword))
                {
                    continue;
                }

                if (declaration.Modifiers.Any(SyntaxKind.ConstKeyword)
                    || declaration.Modifiers.Any(SyntaxKind.StaticKeyword))
                {
                    continue;
                }

                foreach (var variable in declaration.Declaration.Variables)
                {
                    var name = variable.Identifier.ValueText;
                    if (IsUnderscoreCamelCase(name))
                    {
                        continue;
                    }

                    violations.Add(file.CreateViolation(
                        "SYN004",
                        variable.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                        $"私有字段 \"{name}\" 不符合 _camelCase 命名约定",
                        "改为 _camelCase 形式（下划线 + 首字母小写），并用 readonly 修饰不可变字段"));
                }
            }
        }

        return violations;
    }

    /// <summary>SYN005（BAN001）：禁止使用 #region / #endregion 折叠代码。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> NoRegionDirective()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var trivia in file.Unit.DescendantTrivia())
            {
                if (!trivia.IsKind(SyntaxKind.RegionDirectiveTrivia) && !trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia))
                {
                    continue;
                }

                var line = trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                violations.Add(file.CreateViolation(
                    "SYN005",
                    line,
                    "使用了 #region 折叠代码，规范禁止用 region 组织成员",
                    "删除 region，改为按职责拆分文件或用标题注释分段"));
            }
        }

        return violations;
    }

    /// <summary>SYN006（BAN002）：禁止阻塞式等待异步结果（.Result / .Wait() / GetAwaiter().GetResult()）。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> NoBlockingCall()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var access in file.Unit.DescendantNodes().OfType<MemberAccessExpressionSyntax>())
            {
                var name = access.Name.Identifier.ValueText;
                var line = access.Name.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                if (string.Equals(name, "Result", StringComparison.Ordinal) && access.Parent is not InvocationExpressionSyntax)
                {
                    violations.Add(file.CreateViolation(
                        "SYN006",
                        line,
                        "通过 .Result 同步等待异步结果，存在死锁与线程阻塞风险",
                        "改为 await 等待，或让调用链整体转为异步"));
                }

                if (string.Equals(name, "Wait", StringComparison.Ordinal)
                    && access.Parent is InvocationExpressionSyntax invocation
                    && invocation.ArgumentList.Arguments.Count == 0)
                {
                    violations.Add(file.CreateViolation(
                        "SYN006",
                        line,
                        "调用 Task.Wait() 同步阻塞，存在死锁与线程阻塞风险",
                        "改为 await 等待，或让调用链整体转为异步"));
                }
            }

            foreach (var invocation in file.Unit.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Where(item => item.Expression is MemberAccessExpressionSyntax inner
                    && string.Equals(inner.Name.Identifier.ValueText, "GetResult", StringComparison.Ordinal)))
            {
                var line = invocation.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                violations.Add(file.CreateViolation(
                    "SYN006",
                    line,
                    "通过 GetAwaiter().GetResult() 同步等待异步结果，存在死锁与线程阻塞风险",
                    "改为 await 等待，或让调用链整体转为异步"));
            }
        }

        return violations;
    }

    /// <summary>SYN007（BAN003）：禁止 async void 方法（事件处理器除外需登记豁免）。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> NoAsyncVoid()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var method in file.Unit.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                if (!method.Modifiers.Any(SyntaxKind.AsyncKeyword))
                {
                    continue;
                }

                if (method.ReturnType is not PredefinedTypeSyntax predefined || !predefined.Keyword.IsKind(SyntaxKind.VoidKeyword))
                {
                    continue;
                }

                violations.Add(file.CreateViolation(
                    "SYN007",
                    method.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                    $"方法 \"{method.Identifier.ValueText}\" 声明为 async void，异常无法被调用方捕获",
                    "改为 async Task；确属事件处理器时在基线中登记豁免"));
            }
        }

        return violations;
    }

    /// <summary>SYN008（BAN004）：返回 Task / ValueTask 的方法名必须以 Async 结尾。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> AsyncSuffix()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var method in file.Unit.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                if (!ReturnsAwaitable(method.ReturnType))
                {
                    continue;
                }

                var name = method.Identifier.ValueText;
                if (name.EndsWith("Async", StringComparison.Ordinal))
                {
                    continue;
                }

                violations.Add(file.CreateViolation(
                    "SYN008",
                    method.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                    $"方法 \"{name}\" 返回 Task / ValueTask，但名称未以 Async 结尾",
                    "把方法名改为 XxxAsync；若为接口约定不可改名，在基线中登记豁免"));
            }
        }

        return violations;
    }

    /// <summary>SYN009（BAN005）：CancellationToken 参数不得使用 ct 之类的缩写名。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> CancellationTokenNaming()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            foreach (var parameter in file.Unit.DescendantNodes().OfType<ParameterSyntax>())
            {
                var typeText = parameter.Type?.ToString() ?? string.Empty;
                if (!typeText.EndsWith("CancellationToken", StringComparison.Ordinal))
                {
                    continue;
                }

                var name = parameter.Identifier.ValueText;
                if (name.Length > 2)
                {
                    continue;
                }

                violations.Add(file.CreateViolation(
                    "SYN009",
                    parameter.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                    $"CancellationToken 参数名 \"{name}\" 过短，可读性不足",
                    "改为 cancellationToken（或具备业务语义的 xxxToken）"));
            }
        }

        return violations;
    }

    private static void AddTypeNamingViolation(SourceFile file, List<Violation> violations, SyntaxToken identifier, string kind)
    {
        var name = identifier.ValueText;
        if (IsPascalCase(name))
        {
            return;
        }

        violations.Add(file.CreateViolation(
            "SYN003",
            identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
            $"{kind}名 \"{name}\" 不符合帕斯卡拼写",
            "改为帕斯卡拼写（每个单词首字母大写，不使用下划线）"));
    }

    private static bool IsPascalCase(string name)
    {
        if (name.Length == 0 || !char.IsUpper(name[0]))
        {
            return false;
        }

        if (_pascalCaseExceptions.Contains(name, StringComparer.Ordinal))
        {
            return true;
        }

        return !name.Contains('_', StringComparison.Ordinal);
    }

    private static bool IsUnderscoreCamelCase(string name)
    {
        if (name.Length < 2 || name[0] != '_')
        {
            return false;
        }

        return !char.IsUpper(name[1]) && name[1] != '_';
    }

    private static bool ReturnsAwaitable(TypeSyntax returnType)
    {
        var text = returnType.ToString();
        var genericIndex = text.IndexOf('<', StringComparison.Ordinal);
        if (genericIndex >= 0)
        {
            text = text[..genericIndex];
        }

        var dotIndex = text.LastIndexOf('.');
        if (dotIndex >= 0)
        {
            text = text[(dotIndex + 1)..];
        }

        var name = text.Trim();
        return string.Equals(name, "Task", StringComparison.Ordinal) || string.Equals(name, "ValueTask", StringComparison.Ordinal);
    }
}
