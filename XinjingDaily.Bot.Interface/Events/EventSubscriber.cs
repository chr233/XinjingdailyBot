namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件订阅器空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class EventSubscriber : IEventSubscriber
{
    /// <summary>
    /// 订阅事件
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">事件处理器</param>
    /// <returns>用于取消订阅的释放句柄</returns>
    public IDisposable Subscribe(string eventName, EventHandlerAsync handler)
    {
        // TODO: 待实现，将处理器登记到事件名下并返回取消句柄
        throw new NotImplementedException();
    }

    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">要移除的事件处理器</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>取消订阅完成的任务</returns>
    public Task Unsubscribe(string eventName, EventHandlerAsync handler, CancellationToken ct = default)
    {
        // TODO: 待实现，从事件名下移除指定处理器
        throw new NotImplementedException();
    }
}
