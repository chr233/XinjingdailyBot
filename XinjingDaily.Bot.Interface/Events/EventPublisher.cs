namespace XinjingDaily.Bot.Interface.Events;

/// <summary>
/// 事件发布器空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class EventPublisher : IEventPublisher
{
    /// <summary>
    /// 发布事件
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="payload">事件载荷（可空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>发布完成的任务</returns>
    public Task Publish(string eventName, object? payload, CancellationToken ct = default)
    {
        // TODO: 待实现，包装为 EventMessage 并交给事件总线发布
        throw new NotImplementedException();
    }
}
