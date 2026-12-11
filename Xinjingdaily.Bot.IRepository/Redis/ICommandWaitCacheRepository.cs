using XinjingDaily.Bot.Entry.Cache;

namespace XinjingDaily.Bot.IRepository.Redis;

/// <summary>
/// 命令参数等待缓存仓储（Redis CRUD，键 cmd:wait:{userId}:{chatType}:{chatId}）
/// 基于 <see cref="IRedisRepository"/> 泛型基座，方法名不带 Async 后缀
/// </summary>
public interface ICommandWaitCacheRepository
{
    /// <summary>默认 TTL：命令等待 5 分钟（超时自动失效）</summary>
    static readonly TimeSpan DefaultExpiry = TimeSpan.FromMinutes(5);

    /// <summary>构造命令等待缓存键</summary>
    static string KeyOf(int userId, int chatType, long chatId)
        => XinjingDaily.Bot.Infrastructure.Cache.CacheKeys.CommandWaitKey(userId, chatType, chatId);

    /// <summary>读取命令等待缓存</summary>
    /// <param name="key">命令等待缓存键</param>
    /// <returns>命令等待缓存，不存在时返回 null</returns>
    Task<CommandWaitCache?> Get(string key);

    /// <summary>写入命令等待缓存（默认 TTL 5 分钟）</summary>
    /// <param name="key">命令等待缓存键</param>
    /// <param name="wait">命令参数等待缓存</param>
    /// <param name="expiry">过期时间（默认 5 分钟）</param>
    /// <returns>写入成功返回 true</returns>
    Task<bool> Set(string key, CommandWaitCache wait, TimeSpan? expiry = null);

    /// <summary>删除命令等待缓存</summary>
    /// <param name="key">命令等待缓存键</param>
    /// <returns>删除成功返回 true</returns>
    Task<bool> Delete(string key);

    /// <summary>判断命令等待缓存是否存在</summary>
    /// <param name="key">命令等待缓存键</param>
    /// <returns>存在返回 true</returns>
    Task<bool> Exists(string key);

    /// <summary>刷新命令等待缓存剩余生存时间</summary>
    /// <param name="key">命令等待缓存键</param>
    /// <param name="expiry">过期时间（默认 5 分钟）</param>
    /// <returns>刷新成功返回 true</returns>
    Task<bool> RefreshExpire(string key, TimeSpan? expiry = null);

    /// <summary>读取命令等待缓存剩余生存时间</summary>
    /// <param name="key">命令等待缓存键</param>
    /// <returns>剩余生存时间，不存在时返回 null</returns>
    Task<TimeSpan?> GetTimeToLive(string key);
}
