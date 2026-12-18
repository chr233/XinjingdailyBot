namespace XinjingDaily.Bot.System.ScheduleJob.Configs;

/// <summary>
/// 任务计划
/// </summary>
public sealed record ScheduleConfig
{
    /// <summary>
    /// 任务计划
    /// </summary>
    public Dictionary<string, string> Cron { get; set; } = [];
}
