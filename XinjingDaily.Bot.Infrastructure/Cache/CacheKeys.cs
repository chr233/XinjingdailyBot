namespace XinjingDaily.Bot.Infrastructure.Cache;

/// <summary>
/// 业务缓存 Redis Key 构造器（独立于 Context 三级键空间的领域缓存）
/// <list type="bullet">
/// <item>投稿草稿缓存：post:draft:{userId}:{chatType}:{chatId}</item>
/// <item>命令参数等待缓存：cmd:wait:{userId}:{chatType}:{chatId}</item>
/// </list>
/// </summary>
public static class CacheKeys
{
    /// <summary>投稿草稿缓存键</summary>
    public static string PostDraftKey(int userId, int chatType, long chatId) => $"post:draft:{userId}:{chatType}:{chatId}";

    /// <summary>命令参数等待缓存键</summary>
    public static string CommandWaitKey(int userId, int chatType, long chatId) => $"cmd:wait:{userId}:{chatType}:{chatId}";
}
