using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 反馈/精选设置服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class FeedbackService : IFeedbackService
{
    /// <summary>
    /// 获取反馈/精选设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>反馈设置</returns>
    public Task<FeedbackSetting> GetSettings(int botId, CancellationToken ct = default)
    {
        // TODO: 待实现——查询反馈/精选设置
        throw new NotImplementedException();
    }

    /// <summary>
    /// 更新反馈/精选设置
    /// </summary>
    /// <param name="settings">新的设置</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    public Task<bool> UpdateSettings(FeedbackSetting settings, CancellationToken ct = default)
    {
        // TODO: 待实现——更新反馈/精选设置
        throw new NotImplementedException();
    }

    /// <summary>
    /// 扫描并处理到期的反馈/精选任务
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task Scan(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待实现——扫描到期反馈/精选任务并触发 FeedbackDue
        throw new NotImplementedException();
    }

    /// <summary>
    /// 获取投稿的统计信息
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>投稿统计列表</returns>
    public Task<IReadOnlyList<PostStat>> GetPostStats(int postId, CancellationToken ct = default)
    {
        // TODO: 待实现——查询投稿统计信息
        throw new NotImplementedException();
    }
}
