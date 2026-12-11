using XinjingDaily.Bot.Infrastructure.Context;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 登录码（网页登录占位，待 DTO 落地后统一迁移）
/// </summary>
public sealed record LoginCode(string Code, DateTime ExpireAt);

/// <summary>
/// JWT 会话（网页登录占位，待 DTO 落地后统一迁移）
/// </summary>
public sealed record JwtToken(string Token, DateTime ExpireAt);

/// <summary>
/// 机器人设置（占位，待实体/DTO 落地后迁移）
/// </summary>
public sealed record BotSettings(
    int BotId,
    bool AllowSubmit,
    int MaxMediaCount,
    int ExpPerPost,
    int DailyExpLimit);

/// <summary>
/// 投稿草稿（渐进式投稿占位）
/// </summary>
public sealed record Draft(
    int PostId,
    string? Text,
    IReadOnlyList<PostMediaItem> Media);

/// <summary>
/// 媒体项（占位，与 <see cref="PostMediaItem"/> 对齐）
/// </summary>
public sealed record MediaItem(
    string FileId,
    string? Caption,
    string? Type);

/// <summary>
/// 实例级身份（占位，v3 用户域设计）
/// </summary>
public sealed record Identity(
    int BotId,
    string Role,
    bool IsAdmin,
    bool IsBanned);

/// <summary>
/// 榜单类型（占位，待 DTO 层统一后迁移）
/// </summary>
public enum RankingType
{
    Daily,
    Weekly,
    Monthly,
    Total,
}
