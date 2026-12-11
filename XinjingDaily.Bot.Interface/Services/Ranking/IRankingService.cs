using XinjingDaily.Bot.Entry.Entries.Posts;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 榜单服务（v3 帖子域，对应设计文档 4.6 榜单生成）
/// </summary>
public interface IRankingService
{
    /// <summary>
    /// 生成指定时间窗口的榜单
    /// </summary>
    /// <param name="type">榜单类型</param>
    /// <param name="windowStart">统计窗口开始时间</param>
    /// <param name="windowEnd">统计窗口结束时间</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>生成的榜单实体</returns>
    Task<Ranking> Generate(RankingType type, DateTime windowStart, DateTime windowEnd, CancellationToken ct = default);

    /// <summary>
    /// 分页查询最新榜单
    /// </summary>
    /// <param name="type">榜单类型（可为空表示全部类型）</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>榜单列表</returns>
    Task<IReadOnlyList<Ranking>> GetLatest(RankingType? type, int page, int size, CancellationToken ct = default);

    /// <summary>
    /// 按周期起始时间查询指定类型的榜单
    /// </summary>
    /// <param name="type">榜单类型</param>
    /// <param name="startAt">榜单周期起始时间</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>匹配的榜单；未找到返回 null</returns>
    Task<Ranking?> GetByPeriod(RankingType type, DateTime startAt, CancellationToken ct = default);
}
