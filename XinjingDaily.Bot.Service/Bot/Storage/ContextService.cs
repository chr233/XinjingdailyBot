using System;
using System.Collections.Generic;
using System.Text;
using XinjingDaily.Bot.Entry.Entries.Users;
using XinjingDaily.Bot.IRepository.Command;

namespace XinjingDaily.Bot.Service.Bot.Storage;


/// <summary>
/// 消息上下文服务
/// </summary>
public sealed class ContextService (
    ICommandContextRepository _commandContextRepository)
{
    /// <summary>
    /// 取消消息上下文（占位，待接入 v3 上下文 API 后实现）
    /// </summary>
    /// <param name="userInfo">发起取消的用户信息</param>
    /// <returns>取消完成的任务</returns>
    public async Task CancelContext (UserInfo userInfo)
    {
        // TODO: 待实现，调用 IContextService 取消命令等待态/清空投稿草稿
    }
}
