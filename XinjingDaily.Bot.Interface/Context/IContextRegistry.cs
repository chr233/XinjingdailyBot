namespace XinjingDaily.Bot.Interface.Context;

/// <summary>
/// 上下文注册表（v3 基础设施内核）
/// </summary>
public interface IContextRegistry
{
    /// <summary>
    /// 注册上下文类型
    /// </summary>
    /// <param name="contextName">上下文名称</param>
    /// <param name="contextType">上下文类型</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册完成的任务</returns>
    Task Register(string contextName, Type contextType, CancellationToken ct = default);

    /// <summary>
    /// 按名称获取上下文类型
    /// </summary>
    /// <param name="contextName">上下文名称</param>
    /// <returns>上下文类型，未注册时返回 null</returns>
    Type? Resolve(string contextName);

    /// <summary>
    /// 列出全部已注册上下文名称
    /// </summary>
    /// <returns>已注册的上下文名称列表</returns>
    IReadOnlyList<string> List();
}
