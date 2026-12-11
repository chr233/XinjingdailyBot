using XinjingDaily.Bot.Entry.Cache;

namespace XinjingDaily.Bot.IRepository.Redis;

/// <summary>
/// 投稿草稿缓存仓储（Redis CRUD，键 post:draft:{userId}:{chatType}:{chatId}）
/// 基于 <see cref="IRedisRepository"/> 泛型基座，方法名不带 Async 后缀
/// </summary>
public interface IPostDraftCacheRepository
{
    /// <summary>默认 TTL：草稿 30 分钟（与投稿超时一致）</summary>
    static readonly TimeSpan DefaultExpiry = TimeSpan.FromMinutes(30);

    /// <summary>构造草稿缓存键</summary>
    static string KeyOf(int userId, int chatType, long chatId)
        => XinjingDaily.Bot.Infrastructure.Cache.CacheKeys.PostDraftKey(userId, chatType, chatId);

    /// <summary>读取草稿缓存</summary>
    /// <param name="key">草稿缓存键</param>
    /// <returns>草稿缓存，不存在时返回 null</returns>
    Task<PostDraftCache?> Get(string key);

    /// <summary>写入草稿缓存（默认 TTL 30 分钟）</summary>
    /// <param name="key">草稿缓存键</param>
    /// <param name="draft">投稿草稿缓存</param>
    /// <param name="expiry">过期时间（默认 30 分钟）</param>
    /// <returns>写入成功返回 true</returns>
    Task<bool> Set(string key, PostDraftCache draft, TimeSpan? expiry = null);

    /// <summary>删除草稿缓存</summary>
    /// <param name="key">草稿缓存键</param>
    /// <returns>删除成功返回 true</returns>
    Task<bool> Delete(string key);

    /// <summary>判断草稿缓存是否存在</summary>
    /// <param name="key">草稿缓存键</param>
    /// <returns>存在返回 true</returns>
    Task<bool> Exists(string key);

    /// <summary>刷新草稿缓存剩余生存时间</summary>
    /// <param name="key">草稿缓存键</param>
    /// <param name="expiry">过期时间（默认 30 分钟）</param>
    /// <returns>刷新成功返回 true</returns>
    Task<bool> RefreshExpire(string key, TimeSpan? expiry = null);

    /// <summary>读取草稿缓存剩余生存时间</summary>
    /// <param name="key">草稿缓存键</param>
    /// <returns>剩余生存时间，不存在时返回 null</returns>
    Task<TimeSpan?> GetTimeToLive(string key);
}
