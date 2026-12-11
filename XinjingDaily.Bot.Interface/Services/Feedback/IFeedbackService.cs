using XinjingDaily.Bot.Entry.Entries.Posts;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 反馈/精选设置服务（v3 反馈域 + 设置域，对应设计文档 4.8/4.9）
/// </summary>
public interface IFeedbackService
{
    /// <summary>
    /// 获取反馈/精选设置
    /// </summary>
    /// <param name="botId">机器人实例 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>反馈设置</returns>
    Task<FeedbackSetting> GetSettings(int botId, CancellationToken ct = default);

    /// <summary>
    /// 更新反馈/精选设置
    /// </summary>
    /// <param name="settings">新的设置</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    Task<bool> UpdateSettings(FeedbackSetting settings, CancellationToken ct = default);

    /// <summary>
    /// 扫描并处理到期的反馈/精选任务
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task Scan(DateTime now, CancellationToken ct = default);

    /// <summary>
    /// 获取投稿的统计信息
    /// </summary>
    /// <param name="postId">投稿 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>投稿统计列表</returns>
    Task<IReadOnlyList<PostStat>> GetPostStats(int postId, CancellationToken ct = default);
}
