using System.Collections.Concurrent;

namespace XinjingDaily.Bot.Interface.Registry;

/// <summary>
/// 服务注册表空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ServiceRegistry : IServiceRegistry
{
    private readonly ConcurrentDictionary<Type, object> _services = new();

    /// <summary>
    /// 注册服务实例
    /// </summary>
    /// <param name="serviceType">服务类型</param>
    /// <param name="instance">服务实例</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    public Task Register(Type serviceType, object instance, CancellationToken ct = default)
    {
        _services[serviceType] = instance;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 获取服务实例
    /// </summary>
    /// <param name="serviceType">服务类型</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>服务实例，未注册时返回 null</returns>
    public Task<object?> Resolve(Type serviceType, CancellationToken ct = default)
    {
        return Task.FromResult(_services.TryGetValue(serviceType, out var instance) ? instance : null);
    }

    /// <summary>
    /// 注销服务实例
    /// </summary>
    /// <param name="serviceType">服务类型</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注销成功返回 true</returns>
    public Task<bool> Unregister(Type serviceType, CancellationToken ct = default)
    {
        return Task.FromResult(_services.TryRemove(serviceType, out _));
    }
}
