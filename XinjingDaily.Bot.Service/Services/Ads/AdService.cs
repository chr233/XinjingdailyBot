using XinjingDaily.Bot.Entry.Entries.Ads;
using XinjingDaily.Bot.Interface.Services;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 广告服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class AdService : IAdService
{
    /// <summary>
    /// 创建广告计划
    /// </summary>
    /// <param name="advertiserUserId">广告主用户 ID</param>
    /// <param name="title">广告标题</param>
    /// <param name="content">广告内容</param>
    /// <param name="channelId">投放频道 ID</param>
    /// <param name="startAt">投放开始时间</param>
    /// <param name="endAt">投放结束时间</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>创建的广告计划实体</returns>
    public Task<AdPlan> CreatePlan(long advertiserUserId, string title, string content, int channelId, DateTime startAt, DateTime endAt, CancellationToken ct = default)
    {
        // TODO: 待实现——创建广告计划并落库
        throw new NotImplementedException();
    }

    /// <summary>
    /// 分页查询广告主的广告计划
    /// </summary>
    /// <param name="advertiserUserId">广告主用户 ID</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>广告计划列表</returns>
    public Task<IReadOnlyList<AdPlan>> GetPlans(long advertiserUserId, int page, int size, CancellationToken ct = default)
    {
        // TODO: 待实现——分页查询广告主的广告计划
        throw new NotImplementedException();
    }

    /// <summary>
    /// 更新广告计划信息
    /// </summary>
    /// <param name="plan">目标广告计划实体</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>更新是否成功</returns>
    public Task<bool> UpdatePlan(AdPlan plan, CancellationToken ct = default)
    {
        // TODO: 待实现——更新广告计划并触发 AdPlanUpdated
        throw new NotImplementedException();
    }

    /// <summary>
    /// 激活广告计划
    /// </summary>
    /// <param name="planId">广告计划 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>激活是否成功</returns>
    public Task<bool> Activate(int planId, CancellationToken ct = default)
    {
        // TODO: 待实现——激活广告计划
        throw new NotImplementedException();
    }

    /// <summary>
    /// 停用广告计划
    /// </summary>
    /// <param name="planId">广告计划 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>停用是否成功</returns>
    public Task<bool> Disable(int planId, CancellationToken ct = default)
    {
        // TODO: 待实现——停用广告计划
        throw new NotImplementedException();
    }

    /// <summary>
    /// 上传广告素材内容
    /// </summary>
    /// <param name="planId">广告计划 ID</param>
    /// <param name="media">媒体素材</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>上传是否成功</returns>
    public Task<bool> UploadContent(int planId, MediaItem media, CancellationToken ct = default)
    {
        // TODO: 待实现——绑定广告素材到计划
        throw new NotImplementedException();
    }

    /// <summary>
    /// 获取指定时刻处于投放期的广告计划
    /// </summary>
    /// <param name="now">当前时间</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>投放中的广告计划列表</returns>
    public Task<IReadOnlyList<AdPlan>> GetActivePlans(DateTime now, CancellationToken ct = default)
    {
        // TODO: 待实现——按当前时间筛选投放中的广告计划
        throw new NotImplementedException();
    }
}
