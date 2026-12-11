using System.Collections.Concurrent;

namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件处理器注册表空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class EventHandlerRegistry : IEventHandlerRegistry
{
    private readonly ConcurrentDictionary<string, List<EventHandlerAsync>> _handlers = new();

    /// <summary>
    /// 注册事件处理器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">事件处理器</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    public Task Register(string eventName, EventHandlerAsync handler, CancellationToken ct = default)
    {
        // TODO: 待实现，将处理器登记到事件名下
        throw new NotImplementedException();
    }

    /// <summary>
    /// 注销事件处理器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">要注销的事件处理器</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注销完成的任务</returns>
    public Task Unregister(string eventName, EventHandlerAsync handler, CancellationToken ct = default)
    {
        // TODO: 待实现，从事件名下移除指定处理器
        throw new NotImplementedException();
    }

    /// <summary>
    /// 获取事件的所有处理器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <returns>事件处理器列表</returns>
    public IReadOnlyList<EventHandlerAsync> GetHandlers(string eventName)
    {
        // TODO: 待实现，返回事件名下已注册的处理器列表
        throw new NotImplementedException();
    }
}
