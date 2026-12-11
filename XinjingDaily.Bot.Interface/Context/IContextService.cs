using System;
using System.Collections.Generic;
using System.Text;
using Telegram.Bot.Types.Enums;
using XinjingDaily.Bot.Infrastructure.Context;

namespace XinjingDaily.Bot.Interface.Context;

public interface IContextService
{
    // 注：以下 v2 懒加载上下文 API 已被 spec 4.3 三级键空间（UserContext/ChatContext/SessionContext）取代，v3 重构后废弃，暂时注释保留参考
    ///// <summary>
    ///// 创建懒加载私聊上下文（无 IO，首次访问时触发加载；SessionContext 私有会话维度）
    ///// </summary>
    //PrivateContext CreatePrivateContext(int userId, long chatId);

    ///// <summary>
    ///// 创建懒加载群聊上下文（无 IO，首次访问时触发加载；SessionContext 群会话维度 + 命令级群上下文）
    ///// </summary>
    //GroupContext CreateGroupContext(int userId, long chatId, string command);

    ///// <summary>
    ///// 将私聊上下文脏数据写回 Redis + DB（IsDirty=false 时跳过）
    ///// </summary>
    //Task SavePrivateContextAsync(PrivateContext ctx);

    ///// <summary>
    ///// 将群聊上下文脏数据写回 Redis + DB（IsDirty=false 时跳过）
    ///// </summary>
    //Task SaveGroupContextAsync(GroupContext ctx);

    #region spec 4.3 三级键空间 API

    /// <summary>
    /// 获取或创建用户级上下文（user:ctx:{userId}）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <returns>用户级上下文</returns>
    Task<UserContext> GetOrCreateUserContextAsync(int userId);

    /// <summary>
    /// 获取或创建群聊级上下文（chat:ctx:{chatType}:{chatId}）
    /// </summary>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>群聊级上下文</returns>
    Task<ChatContext> GetOrCreateChatContextAsync(ChatType chatType, long chatId);

    /// <summary>
    /// 获取或创建用户会话级上下文（session:ctx:{userId}:{chatType}:{chatId}，Redis 未命中时回源 DB）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>用户会话级上下文</returns>
    Task<SessionContext> GetOrCreateSessionContextAsync(int userId, ChatType chatType, long chatId);

    /// <summary>
    /// 写回用户级上下文（Redis，带 TTL）
    /// </summary>
    /// <param name="ctx">用户级上下文</param>
    /// <returns>写回完成的任务</returns>
    Task UpdateUserContextAsync(UserContext ctx);

    /// <summary>
    /// 写回群聊级上下文（Redis，带 TTL）
    /// </summary>
    /// <param name="ctx">群聊级上下文</param>
    /// <returns>写回完成的任务</returns>
    Task UpdateChatContextAsync(ChatContext ctx);

    /// <summary>
    /// 写回用户会话级上下文（Redis + DB）
    /// </summary>
    /// <param name="ctx">用户会话级上下文</param>
    /// <returns>写回完成的任务</returns>
    Task UpdateSessionContextAsync(SessionContext ctx);

    /// <summary>
    /// 清除用户会话级上下文（Redis 键删除；DB 记录由下次写入覆盖）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>清除完成的任务</returns>
    Task ClearSessionContextAsync(int userId, ChatType chatType, long chatId);

    #endregion

    #region 投稿 Context（PostContext 载荷，挂 SessionContext 键空间）

    /// <summary>
    /// 获取或创建投稿 Context（SessionContext.Post；Redis 未命中时回源 PostDraftCache）
    /// </summary>
    Task<PostContext> GetOrCreatePostContext(int userId, ChatType chatType, long chatId);

    /// <summary>
    /// 写回投稿 Context（同步 SessionContext.Post + post:draft Redis 载体，TTL 30 分钟）
    /// </summary>
    Task UpdatePostContext(PostContext post);

    /// <summary>
    /// 清除投稿 Context（清理 SessionContext.Post + post:draft 键）
    /// </summary>
    Task ClearPostContext(int userId, ChatType chatType, long chatId);

    #endregion

    #region 命令 Context（命令多步参数收集，PendingCommandContext 载荷）

    /// <summary>
    /// 启动命令多步参数收集：声明参数清单后缺参进入等待态（写 cmd:wait 键 + SessionContext.PendingCommand）
    /// 下一条用户消息通过 <see cref="GetPendingCommand"/> 自动路由到等待中的命令
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <param name="command">命令名</param>
    /// <param name="paramSpecs">参数清单声明</param>
    /// <param name="timeout">等待超时（默认 5 分钟）</param>
    /// <returns>启动完成的任务</returns>
    Task BeginCommand(int userId, ChatType chatType, long chatId, string command, IReadOnlyList<CommandParamSpec> paramSpecs, TimeSpan? timeout = null);

    /// <summary>
    /// 查询当前等待中的命令 Context（无等待态返回 null；过期自动清理返回 null）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>待执行命令 Context，无等待态时返回 null</returns>
    Task<PendingCommandContext?> GetPendingCommand(int userId, ChatType chatType, long chatId);

    /// <summary>
    /// 收集下一个参数：已收集一个参数仍在等待返回 Collected；收齐返回 Completed 并清理等待态；
    /// 无等待命令返回 NotFound；等待态过期返回 Expired 并清理
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <param name="value">用户输入的参数值</param>
    /// <returns>参数收集结果</returns>
    Task<CommandCollectResult> CollectNextParam(int userId, ChatType chatType, long chatId, string value);

    /// <summary>
    /// 手动取消命令等待态（清理 cmd:wait 键 + SessionContext.PendingCommand）
    /// </summary>
    /// <param name="userId">用户 ID</param>
    /// <param name="chatType">Telegram ChatType</param>
    /// <param name="chatId">Telegram Chat ID</param>
    /// <returns>取消完成的任务</returns>
    Task CancelCommand(int userId, ChatType chatType, long chatId);

    #endregion
}
