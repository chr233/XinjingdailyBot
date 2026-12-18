using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 文件布局规则（LAY001）：一个 .cs 文件只承载一个同名主类型，文件名必须与首个类型名一致。
/// </summary>
public static class LayoutRules
{
    private static readonly string[] _exemptFileNames = ["Program", "AssemblyInfo"];

    /// <summary>LAY001：文件名与文件内首个类型名一致。</summary>
    /// <returns>违规列表。</returns>
    public static IReadOnlyList<Violation> FileNameMatchesPrimaryType()
    {
        var violations = new List<Violation>();
        foreach (var file in SyntaxIndex.Files)
        {
            var fileStem = Path.GetFileNameWithoutExtension(file.AbsolutePath);
            if (_exemptFileNames.Contains(fileStem, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            var firstType = file.Unit.DescendantNodes().OfType<BaseTypeDeclarationSyntax>().FirstOrDefault();
            if (firstType is null)
            {
                continue;
            }

            var typeName = firstType.Identifier.ValueText;
            if (string.Equals(typeName, fileStem, StringComparison.Ordinal))
            {
                continue;
            }

            violations.Add(file.CreateViolation(
                "LAY001",
                firstType.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                $"文件名为 {fileStem}.cs，但首个类型是 {typeName}，主类型与文件名不一致",
                $"把 {typeName} 拆到 {typeName}.cs，或把该文件重命名为 {typeName}.cs"));
        }

        return violations;
    }
}
