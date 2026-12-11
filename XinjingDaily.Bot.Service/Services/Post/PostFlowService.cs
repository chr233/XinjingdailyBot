using Telegram.Bot.Types.Enums;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.Interface.Services;
using Channel = XinjingDaily.Bot.Entry.Entries.Channel.Channel;

namespace XinjingDaily.Bot.Service.Services;

/// <summary>
/// 投稿流程服务空实现（v3 占位，待实现）
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class PostFlowService : IPostFlowService
{
    /// <summary>
    /// 单次投稿：直接提交完整投稿
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="channel">目标频道</param>
    /// <param name="media">媒体素材列表</param>
    /// <param name="text">投稿文本（可为空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>创建的投稿实体</returns>
    public Task<PostInfo> SubmitOnce(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, Channel channel, MediaItem[] media, string? text, CancellationToken ct = default)
    {
        // TODO: 待实现——创建投稿并直接进入审核链路
        throw new NotImplementedException();
    }

    /// <summary>
    /// 启动渐进式投稿（对应 /post 命令，触发 PostSubmitted 事件）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="channel">目标频道（可为空，后续选择）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task StartProgressive(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, Channel? channel, CancellationToken ct = default)
    {
        // TODO: 待实现——创建渐进式投稿草稿并触发 PostSubmitted
        throw new NotImplementedException();
    }

    /// <summary>
    /// 向渐进式投稿草稿追加媒体素材
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="media">新增媒体素材</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task CollectMedia(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, MediaItem media, CancellationToken ct = default)
    {
        // TODO: 待实现——向草稿追加媒体素材（上限 9 条）
        throw new NotImplementedException();
    }

    /// <summary>
    /// 向渐进式投稿草稿追加文本内容
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="text">追加的文本</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task CollectText(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, string text, CancellationToken ct = default)
    {
        // TODO: 待实现——向草稿追加文本内容
        throw new NotImplementedException();
    }

    /// <summary>
    /// 提交渐进式投稿（对应 /done 命令，触发 PostApproved / PostRejected 事件）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task SubmitProgressive(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, CancellationToken ct = default)
    {
        // TODO: 待实现——提交草稿进入审核并触发 PostApproved/PostRejected
        throw new NotImplementedException();
    }

    /// <summary>
    /// 取消渐进式投稿并销毁草稿（对应 /cancel 命令）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    public Task CancelProgressive(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, CancellationToken ct = default)
    {
        // TODO: 待实现——销毁投稿草稿
        throw new NotImplementedException();
    }

    /// <summary>
    /// 获取当前渐进式投稿草稿（无草稿返回 null）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>投稿草稿；无草稿时返回 null</returns>
    public Task<Draft?> GetDraft(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, CancellationToken ct = default)
    {
        // TODO: 待实现——读取当前投稿草稿，无草稿返回 null
        throw new NotImplementedException();
    }
}
