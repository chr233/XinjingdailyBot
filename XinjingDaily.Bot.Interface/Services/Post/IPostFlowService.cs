using Telegram.Bot.Types.Enums;
using XinjingDaily.Bot.Entry.Entries.Posts;

namespace XinjingDaily.Bot.Interface.Services;

/// <summary>
/// 投稿流程服务（v3 帖子域，对应设计文档 4.2 单次投稿 + 4.3 渐进式投稿）
/// </summary>
public interface IPostFlowService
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
    Task<PostInfo> SubmitOnce(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, global::XinjingDaily.Bot.Entry.Entries.Channel.Channel channel, MediaItem[] media, string? text, CancellationToken ct = default);

    /// <summary>
    /// 启动渐进式投稿（对应 /post 命令，触发 PostSubmitted 事件）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="channel">目标频道（可为空，后续选择）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task StartProgressive(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, global::XinjingDaily.Bot.Entry.Entries.Channel.Channel? channel, CancellationToken ct = default);

    /// <summary>
    /// 向渐进式投稿草稿追加媒体素材
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="media">新增媒体素材</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task CollectMedia(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, MediaItem media, CancellationToken ct = default);

    /// <summary>
    /// 向渐进式投稿草稿追加文本内容
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="text">追加的文本</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task CollectText(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, string text, CancellationToken ct = default);

    /// <summary>
    /// 提交渐进式投稿（对应 /done 命令，触发 PostApproved / PostRejected 事件）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task SubmitProgressive(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, CancellationToken ct = default);

    /// <summary>
    /// 取消渐进式投稿并销毁草稿（对应 /cancel 命令）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>表示异步操作的任务</returns>
    Task CancelProgressive(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, CancellationToken ct = default);

    /// <summary>
    /// 获取当前渐进式投稿草稿（无草稿返回 null）
    /// </summary>
    /// <param name="user">投稿用户实体</param>
    /// <param name="chatType">会话类型</param>
    /// <param name="chatId">会话 ID</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>投稿草稿；无草稿时返回 null</returns>
    Task<Draft?> GetDraft(global::XinjingDaily.Bot.Entry.Entries.Users.UserInfo user, ChatType chatType, long chatId, CancellationToken ct = default);
}
