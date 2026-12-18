namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// 一个 csproj 的解析结果。
/// </summary>
public sealed record ProjectInfo
{
    /// <summary>项目名，等于 csproj 文件名（不含扩展名）。</summary>
    public required string Name { get; init; }

    /// <summary>仓库相对路径。</summary>
    public required string RelativePath { get; init; }

    /// <summary>绝对路径。</summary>
    public required string AbsolutePath { get; init; }

    /// <summary>ProjectReference 列表。</summary>
    public required IReadOnlyList<ProjectReferenceInfo> ProjectReferences { get; init; }

    /// <summary>PackageReference 列表。</summary>
    public required IReadOnlyList<PackageReferenceInfo> PackageReferences { get; init; }

    /// <summary>被引用项目名称集合。</summary>
    public IEnumerable<string> ReferencedProjectNames => ProjectReferences.Select(reference => reference.Name);

    /// <summary>是否为测试项目。</summary>
    public bool IsTestProject => string.Equals(Name, "XinjingDaily.Bot.Test", StringComparison.OrdinalIgnoreCase);
}
