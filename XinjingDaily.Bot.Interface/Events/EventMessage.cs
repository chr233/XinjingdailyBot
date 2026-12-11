namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件载荷
/// </summary>
/// <param name="EventName">事件名称</param>
/// <param name="Payload">事件负载（可空）</param>
/// <param name="OccurredAt">事件发生时间</param>
public sealed record EventMessage(string EventName, object? Payload, DateTime OccurredAt)
{
    /// <summary>
    /// 以当前 UTC 时间构造事件载荷
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="payload">事件负载（可空）</param>
    public EventMessage(string eventName, object? payload) : this(eventName, payload, DateTime.UtcNow) { }
}
