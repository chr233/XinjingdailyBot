namespace XinjingDaily.Bot.Infrastructure.Enums;

public enum EBotStatus : byte
{
    /// <summary>已停止（未在长轮询）。</summary>
    Stopped,

    /// <summary>启动中（正在校验 Token / 建立客户端）。</summary>
    Starting,

    /// <summary>运行中（长轮询循环存活）。</summary>
    Running,

    /// <summary>故障（轮询任务异常结束，等待巡检自愈或人工重启）。</summary>
    Faulted
}
