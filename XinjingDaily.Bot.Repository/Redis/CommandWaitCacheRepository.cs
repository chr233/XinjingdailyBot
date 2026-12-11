using XinjingDaily.Bot.Entry.Cache;
using XinjingDaily.Bot.IRepository.Redis;

namespace XinjingDaily.Bot.Repository.Redis;

/// <summary>
/// 命令参数等待缓存仓储实现（基于 IRedisRepository 泛型基座）
/// 键 cmd:wait:{userId}:{chatType}:{chatId}，默认 TTL 5 分钟（超时自动失效）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class CommandWaitCacheRepository(IRedisRepository _redis) : ICommandWaitCacheRepository
{
    /// <inheritdoc />
    public async Task<CommandWaitCache?> Get(string key)
        => await _redis.GetAsync<CommandWaitCache>(key).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> Set(string key, CommandWaitCache wait, TimeSpan? expiry = null)
        => await _redis.SetAsync(key, wait, expiry ?? ICommandWaitCacheRepository.DefaultExpiry).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> Delete(string key)
        => await _redis.DeleteAsync(key).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> Exists(string key)
        => await _redis.ExistsAsync(key).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<bool> RefreshExpire(string key, TimeSpan? expiry = null)
        => await _redis.RefreshExpireAsync(key, expiry ?? ICommandWaitCacheRepository.DefaultExpiry).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<TimeSpan?> GetTimeToLive(string key)
        => await _redis.GetTimeToLiveAsync(key).ConfigureAwait(false);
}
