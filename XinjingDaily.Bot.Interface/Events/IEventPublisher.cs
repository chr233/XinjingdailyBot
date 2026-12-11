namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件发布器（v3 基础设施内核，IEventBus 的发布面）
/// </summary>
public interface IEventPublisher
{
    /// <summary>
    /// 发布事件
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="payload">事件载荷（可空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>发布完成的任务</returns>
    Task Publish(string eventName, object? payload, CancellationToken ct = default);
}
