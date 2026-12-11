using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Bot;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Channel;

/// <summary>
/// 棰戦亾浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class BotInfoRepository(ISqlSugarClient db) : Repository<BotInfo, string>(db)
{


    //public async Task UpdateBotStatus(string botId, EBotStatus status, CancellationToken ct = default)
    //{
    //    var botInfo = await QueryByIdAsync(botId, ct);
    //    if (botInfo is null)
    //    {
    //        throw new Exception($"机器人信息不存在: {botId}");
    //    }
    //    botInfo.Status = status;
    //    botInfo.ModifyAt = DateTime.UtcNow;
    //    await UpdateAsync(botInfo, ct);
    //}
}
