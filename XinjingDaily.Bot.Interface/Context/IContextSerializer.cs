namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 上下文载荷序列化器（v3 基础设施内核）
/// </summary>
public interface IContextSerializer
{
    /// <summary>
    /// 序列化上下文载荷
    /// </summary>
    /// <param name="dto">上下文 Redis 载荷</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>序列化后的 JSON 字符串</returns>
    Task<string> Serialize(global::XinjingDaily.Bot.Infrastructure.Context.ContextRedisDto dto, CancellationToken ct = default);

    /// <summary>
    /// 反序列化上下文载荷
    /// </summary>
    /// <param name="json">JSON 字符串</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>反序列化后的上下文载荷，失败时返回 null</returns>
    Task<global::XinjingDaily.Bot.Infrastructure.Context.ContextRedisDto?> Deserialize(string json, CancellationToken ct = default);
}
