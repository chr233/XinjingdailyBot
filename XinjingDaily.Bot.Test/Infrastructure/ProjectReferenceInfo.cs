namespace XinjingDaily.Bot.Test.Infrastructure;

/// <summary>
/// csproj 中的一条 ProjectReference。
/// </summary>
/// <param name="Name">被引用项目名（不含扩展名）。</param>
/// <param name="Line">该引用在 csproj 中的行号，取不到时为 0。</param>
public sealed record ProjectReferenceInfo(string Name, int Line);
