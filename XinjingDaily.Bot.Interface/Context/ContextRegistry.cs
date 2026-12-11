using System.Collections.Concurrent;

namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 上下文注册表空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class ContextRegistry : IContextRegistry
{
    private readonly ConcurrentDictionary<string, Type> _registry = new();

    /// <summary>
    /// 注册上下文类型
    /// </summary>
    /// <param name="contextName">上下文名称</param>
    /// <param name="contextType">上下文类型</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    public Task Register(string contextName, Type contextType, CancellationToken ct = default)
    {
        _registry[contextName] = contextType;
        return Task.CompletedTask;
    }

    /// <summary>
    /// 按名称获取上下文类型
    /// </summary>
    /// <param name="contextName">上下文名称</param>
    /// <returns>上下文类型，未注册时返回 null</returns>
    public Type? Resolve(string contextName)
    {
        return _registry.TryGetValue(contextName, out var type) ? type : null;
    }

    /// <summary>
    /// 列出全部已注册上下文名称
    /// </summary>
    /// <returns>已注册的上下文名称列表</returns>
    public IReadOnlyList<string> List()
    {
        return _registry.Keys.ToList();
    }
}
