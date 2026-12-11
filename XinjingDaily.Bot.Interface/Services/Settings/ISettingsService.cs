namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 机器人设置服务（v3 设置域，对应设计文档 4.9）
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// 获取机器人实例设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>机器人设置</returns>
    Task<BotSettings> Get(int botId, CancellationToken ct = default);

    /// <summary>
    /// 更新机器人实例设置
    /// </summary>
    /// <param name="settings">新的设置</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    Task<bool> Update(BotSettings settings, CancellationToken ct = default);
}
