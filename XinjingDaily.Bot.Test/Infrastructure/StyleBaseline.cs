using System.Globalization;
using System.Text;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 存量违规基线：<c>XinjingDaily.Bot.Test\CodeStyle.baseline.txt</c> 的加载与断言辅助。
/// 命中基线 → 视为存量放行；未命中 → 失败；基线条目已不存在对应违规 → 同样失败（防止基线腐烂）。
/// </summary>
public static class StyleBaseline
{
    /// <summary>基线文件名。</summary>
    public const string FileName = "CodeStyle.baseline.txt";

    private const string DumpEnvironmentVariable = "XINJING_CODESTYLE_DUMP";
    private const int MaxDisplayCount = 50;

    private static readonly Lazy<IReadOnlyDictionary<string, int>> _entriesLazy =
        new(LoadEntries, LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly object _dumpSyncRoot = new();

    /// <summary>基线条目：键为 <c>相对路径|规则ID</c>，值为该条目在基线文件中的行号。</summary>
    public static IReadOnlyDictionary<string, int> Entries => _entriesLazy.Value;

    /// <summary>基线文件绝对路径（按仓库根相对路径读取，避免输出目录副本过期）。</summary>
    public static string BaselinePath => Path.Combine(RepoLayout.Root, "XinjingDaily.Bot.Test", FileName);

    /// <summary>按规则定义收集违规并断言不存在新增违规。</summary>
    /// <param name="rule">规则定义。</param>
    public static void AssertNoNewViolation(StyleRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        AssertNoNewViolation(rule.Id, rule.Collect());
    }

    /// <summary>断言指定规则的违规全部已在基线中登记，且基线没有冗余条目。</summary>
    /// <param name="ruleId">规则编号。</param>
    /// <param name="violations">该规则收集到的全部违规。</param>
    public static void AssertNoNewViolation(string ruleId, IEnumerable<Violation> violations)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleId);
        ArgumentNullException.ThrowIfNull(violations);

        var collected = violations.ToList();
        collected.Sort(CompareViolation);
        Dump(ruleId, collected);

        var mismatched = collected.Where(violation => !string.Equals(violation.RuleId, ruleId, StringComparison.Ordinal)).ToList();
        var entries = Entries;
        var newViolations = collected.Where(violation => !entries.ContainsKey(violation.BaselineKey)).ToList();
        var reportedKeys = collected.Select(violation => violation.BaselineKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var staleEntries = entries
            .Where(pair => string.Equals(RuleIdOf(pair.Key), ruleId, StringComparison.Ordinal)
                && !reportedKeys.Contains(pair.Key))
            .OrderBy(pair => pair.Value)
            .ToList();

        if (newViolations.Count == 0 && staleEntries.Count == 0 && mismatched.Count == 0)
        {
            return;
        }

        var builder = new StringBuilder();
        builder.AppendLine(string.Concat(
            "规则 ", ruleId, " 未通过：新增违规 ", newViolations.Count.ToString(CultureInfo.InvariantCulture),
            " 条，基线冗余 ", staleEntries.Count.ToString(CultureInfo.InvariantCulture), " 条。"));

        if (mismatched.Count > 0)
        {
            builder.AppendLine("规则实现返回了与规则编号不一致的违规（实现缺陷，请修正规则代码）：");
            AppendViolations(builder, mismatched);
        }

        if (newViolations.Count > 0)
        {
            builder.AppendLine("以下违规不在基线中，必须修复：");
            AppendViolations(builder, newViolations);
        }

        if (staleEntries.Count > 0)
        {
            builder.AppendLine(string.Concat("以下基线条目已不存在对应违规，请从 ", BaselinePath, " 删除："));
            foreach (var pair in staleEntries)
            {
                builder.AppendLine(string.Concat("  第 ", pair.Value.ToString(CultureInfo.InvariantCulture), " 行: ", pair.Key));
            }
        }

        builder.AppendLine(string.Concat(
            "确认为历史存量时，可把 <相对路径>|<规则ID> 追加到 ", BaselinePath, "；不要为了变绿而清空基线。"));

        Assert.Fail(builder.ToString());
    }

    private static void AppendViolations(StringBuilder builder, IReadOnlyList<Violation> violations)
    {
        var limit = Math.Min(violations.Count, MaxDisplayCount);
        for (var index = 0; index < limit; index++)
        {
            builder.AppendLine(violations[index].ToDisplayString());
        }

        if (violations.Count > limit)
        {
            builder.AppendLine(string.Concat("  …… 其余 ", (violations.Count - limit).ToString(CultureInfo.InvariantCulture), " 条已省略"));
        }
    }

    private static int CompareViolation(Violation left, Violation right)
    {
        var byPath = string.Compare(left.FilePath, right.FilePath, StringComparison.OrdinalIgnoreCase);
        if (byPath != 0)
        {
            return byPath;
        }

        return Nullable.Compare(left.Line, right.Line);
    }

    private static string RuleIdOf(string baselineKey)
    {
        var separator = baselineKey.LastIndexOf('|');
        return separator < 0 ? string.Empty : baselineKey[(separator + 1)..];
    }

    private static void Dump(string ruleId, IReadOnlyList<Violation> violations)
    {
        var target = Environment.GetEnvironmentVariable(DumpEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(target) || violations.Count == 0)
        {
            return;
        }

        var builder = new StringBuilder();
        foreach (var violation in violations)
        {
            builder
                .Append(ruleId)
                .Append('\t')
                .Append(violation.FilePath)
                .Append('\t')
                .Append(violation.Line?.ToString(CultureInfo.InvariantCulture) ?? string.Empty)
                .AppendLine();
        }

        lock (_dumpSyncRoot)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(target)) ?? RepoLayout.Root);
            File.AppendAllText(target, builder.ToString(), SyntaxIndex.Utf8WithoutBom);
        }
    }

    private static IReadOnlyDictionary<string, int> LoadEntries()
    {
        var entries = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var path = BaselinePath;
        if (!File.Exists(path))
        {
            return entries;
        }

        var lines = File.ReadAllLines(path);
        for (var index = 0; index < lines.Length; index++)
        {
            var line = lines[index].Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (!line.Contains('|', StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"基线文件格式非法（缺少 |）：第 {(index + 1).ToString(CultureInfo.InvariantCulture)} 行 {line}");
            }

            entries[line] = index + 1;
        }

        return entries;
    }
}
