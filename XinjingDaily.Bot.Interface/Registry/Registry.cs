using System.Collections.Concurrent;

namespace XinjingDaily.Bot.Interface.Registry;

/// <summary>
/// 通用注册表空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class Registry : IRegistry
{
    private readonly ConcurrentDictionary<string, object?> _store = new();

    /// <summary>
    /// 注册键值
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="value">值（可空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    public Task Set(string key, object? value, CancellationToken ct = default)
    {
        _store[key] = value;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 获取键值
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>键对应的值，不存在时返回 null</returns>
    public Task<object?> Get(string key, CancellationToken ct = default)
    {
        return Task.FromResult(_store.TryGetValue(key, out var value) ? value : null);
    }

    /// <summary>
    /// 移除键值
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>移除成功返回 true</returns>
    public Task<bool> Remove(string key, CancellationToken ct = default)
    {
        return Task.FromResult(_store.TryRemove(key, out _));
    }

    /// <summary>
    /// 是否包含键
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>包含该键返回 true</returns>
    public Task<bool> Contains(string key, CancellationToken ct = default)
    {
        return Task.FromResult(_store.ContainsKey(key));
    }
}
