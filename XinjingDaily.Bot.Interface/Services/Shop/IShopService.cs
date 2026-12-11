using XinjingDaily.Bot.Entry.Entries.Users;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 商店/道具服务（v3 用户域，对应设计文档 4.1 GrantItem/UseItem）
/// </summary>
public interface IShopService
{
    /// <summary>
    /// 发放道具到用户背包
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="itemId">道具 ID</param>
    /// <param name="count">发放数量</param>
    /// <param name="reason">发放原因说明</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>发放是否成功</returns>
    Task<bool> GrantItem(long userId, int itemId, int count, string reason, CancellationToken ct = default);

    /// <summary>
    /// 使用背包中的道具（对应 /use 命令，成功后触发 ItemUsed）
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="userItemId">用户背包道具记录 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>使用是否成功</returns>
    Task<bool> UseItem(long userId, int userItemId, CancellationToken ct = default);

    /// <summary>
    /// 分页查询用户背包道具
    /// </summary>
    /// <param name="userId">用户主键</param>
    /// <param name="page">页码（从 1 开始）</param>
    /// <param name="size">每页条数</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>用户道具列表</returns>
    Task<IReadOnlyList<UserItem>> GetBag(long userId, int page, int size, CancellationToken ct = default);
}
