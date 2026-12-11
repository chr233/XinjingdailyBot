namespace XinjingDaily.Bot.Interface.Registry;

/// <summary>
/// 服务注册表（v3 基础设施内核）
/// </summary>
public interface IServiceRegistry
{
    /// <summary>
    /// 注册服务实例
    /// </summary>
    /// <param name="serviceType">服务类型</param>
    /// <param name="instance">服务实例</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    Task Register(Type serviceType, object instance, CancellationToken ct = default);

    /// <summary>
    /// 获取服务实例
    /// </summary>
    /// <param name="serviceType">服务类型</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>服务实例，未注册时返回 null</returns>
    Task<object?> Resolve(Type serviceType, CancellationToken ct = default);

    /// <summary>
    /// 注销服务实例
    /// </summary>
    /// <param name="serviceType">服务类型</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注销成功返回 true</returns>
    Task<bool> Unregister(Type serviceType, CancellationToken ct = default);
}
