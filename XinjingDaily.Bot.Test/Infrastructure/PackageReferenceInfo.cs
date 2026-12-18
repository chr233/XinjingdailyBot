namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// csproj 中的一条 PackageReference。
/// </summary>
/// <param name="Id">包名。</param>
/// <param name="Version">内联版本号；遵循 CPM 时应为 <see langword="null"/>。</param>
/// <param name="Line">该引用在 csproj 中的行号，取不到时为 0。</param>
public sealed record PackageReferenceInfo(string Id, string? Version, int Line);
