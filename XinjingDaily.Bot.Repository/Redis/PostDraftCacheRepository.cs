using XinjingDaily.Bot.Entry.Cache;
using XinjingDaily.Bot.IRepository.Redis;

namespace XinjingDaily.Bot.Repository.Redis;

/// <summary>
/// 投稿草稿缓存仓储实现（基于 IRedisRepository 泛型基座）
/// 键 post:draft:{userId}:{chatType}:{chatId}，默认 TTL 30 分钟
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class PostDraftCacheRepository(IRedisRepository _redis) : IPostDraftCacheRepository
{
    /// <inheritdoc />
    public async Task<PostDraftCache?> Get(string key)
        => await _redis.GetAsync<PostDraftCache>(key).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> Set(string key, PostDraftCache draft, TimeSpan? expiry = null)
        => await _redis.SetAsync(key, draft, expiry ?? IPostDraftCacheRepository.DefaultExpiry).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> Delete(string key)
        => await _redis.DeleteAsync(key).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> Exists(string key)
        => await _redis.ExistsAsync(key).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> RefreshExpire(string key, TimeSpan? expiry = null)
        => await _redis.RefreshExpireAsync(key, expiry ?? IPostDraftCacheRepository.DefaultExpiry).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<TimeSpan?> GetTimeToLive(string key)
        => await _redis.GetTimeToLiveAsync(key).ConfigureAwait(false);
}
