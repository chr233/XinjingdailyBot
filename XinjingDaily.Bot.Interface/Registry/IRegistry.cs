namespace XinjingDaily.Bot.Interface.Registry;

/// <summary>
/// 通用注册表（v3 基础设施内核）
/// </summary>
public interface IRegistry
{
    /// <summary>
    /// 注册键值
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="value">值（可空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    Task Set(string key, object? value, CancellationToken ct = default);

    /// <summary>
    /// 获取键值
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>键对应的值，不存在时返回 null</returns>
    Task<object?> Get(string key, CancellationToken ct = default);

    /// <summary>
    /// 移除键值
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>移除成功返回 true</returns>
    Task<bool> Remove(string key, CancellationToken ct = default);

    /// <summary>
    /// 是否包含键
    /// </summary>
    /// <param name="key">键</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>包含该键返回 true</returns>
    Task<bool> Contains(string key, CancellationToken ct = default);
}
