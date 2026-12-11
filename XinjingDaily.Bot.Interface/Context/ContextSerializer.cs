using System.Text.Json;

namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 上下文载荷序列化器空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ContextSerializer : IContextSerializer
{
    /// <summary>
    /// 序列化上下文载荷
    /// </summary>
    /// <param name="dto">上下文 Redis 载荷</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>序列化后的 JSON 字符串</returns>
    public Task<string> Serialize(global::XinjingDaily.Bot.Infrastructure.Context.ContextRedisDto dto, CancellationToken ct = default)
    {
        return Task.FromResult(JsonSerializer.Serialize(dto));
    }

    /// <summary>
    /// 反序列化上下文载荷
    /// </summary>
    /// <param name="json">JSON 字符串</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>反序列化后的上下文载荷，失败时返回 null</returns>
    public Task<global::XinjingDaily.Bot.Infrastructure.Context.ContextRedisDto?> Deserialize(string json, CancellationToken ct = default)
    {
        return Task.FromResult(JsonSerializer.Deserialize<global::XinjingDaily.Bot.Infrastructure.Context.ContextRedisDto>(json));
    }
}
