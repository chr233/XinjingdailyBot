namespace XinjingDaily.Bot.Infrastructure.Caching.Redis;

public sealed record UserClaimCache
{
    private int UserId { get; init; }
    public List<string> ClaimKeys { get; init; } = [];
}
