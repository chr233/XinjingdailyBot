namespace XinjingDaily.Bot.Infrastructure.Caching.Redis;

public sealed record UserBadgeCache
{
    private int UserId { get; init; }
    public List<string> BadgeNames { get; init; } = [];
}
