namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件处理器委托
/// </summary>
public delegate Task EventHandlerAsync(EventMessage message, CancellationToken ct = default);

/// <summary>
/// 事件总线（v3 基础设施内核）
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// 发布事件
    /// </summary>
    /// <param name="message">事件载荷</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>发布完成的任务</returns>
    Task Publish(EventMessage message, CancellationToken ct = default);

    /// <summary>
    /// 订阅事件
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">事件处理器</param>
    /// <returns>用于取消订阅的释放句柄</returns>
    IDisposable Subscribe(string eventName, EventHandlerAsync handler);

    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">要移除的事件处理器</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>取消订阅完成的任务</returns>
    Task Unsubscribe(string eventName, EventHandlerAsync handler, CancellationToken ct = default);
}
