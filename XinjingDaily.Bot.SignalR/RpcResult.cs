namespace XinjingDaily.Bot.SignalR;

/// <summary>
/// RPC 通用返回（v3 SignalR 域，对应设计文档 7.2）。Success 表示是否成功，Message 表示错误信息，Data 表示业务数据。
/// </summary>
/// <typeparam name="T">业务数据类型</typeparam>
public sealed record RpcResult<T>(bool Success, string? Message, T? Data)
{
    /// <summary>
    /// 构造成功结果
    /// </summary>
    /// <param name="data">业务数据</param>
    /// <returns>成功结果</returns>
    public static RpcResult<T> Ok(T? data) => new(true, null, data);

    /// <summary>
    /// 构造失败结果
    /// </summary>
    /// <param name="message">错误信息</param>
    /// <returns>失败结果</returns>
    public static RpcResult<T> Fail(string message) => new(false, message, default);
}
