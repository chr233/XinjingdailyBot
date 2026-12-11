using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 机器人设置服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class SettingsService : ISettingsService
{
    /// <summary>
    /// 获取机器人实例设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>机器人设置</returns>
    public Task<BotSettings> Get(int botId, CancellationToken ct = default)
    {
        // TODO: 待实现——查询机器人实例设置
        throw new NotImplementedException();
    }

    /// <summary>
    /// 更新机器人实例设置
    /// </summary>
    /// <param name="settings">新的设置</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    public Task<bool> Update(BotSettings settings, CancellationToken ct = default)
    {
        // TODO: 待实现——更新机器人实例设置并触发 BotSettingsChanged
        throw new NotImplementedException();
    }
}
