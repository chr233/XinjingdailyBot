namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件处理器注册表（v3 基础设施内核）
/// </summary>
public interface IEventHandlerRegistry
{
    /// <summary>
    /// 注册事件处理器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">事件处理器</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    Task Register(string eventName, EventHandlerAsync handler, CancellationToken ct = default);

    /// <summary>
    /// 注销事件处理器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="handler">要注销的事件处理器</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注销完成的任务</returns>
    Task Unregister(string eventName, EventHandlerAsync handler, CancellationToken ct = default);

    /// <summary>
    /// 获取事件的所有处理器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <returns>事件处理器列表</returns>
    IReadOnlyList<EventHandlerAsync> GetHandlers(string eventName);
}
