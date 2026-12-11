using SqlSugar;
using XinjingDaily.Bot.Entry.Entries.Settings;
using XinjingDaily.Bot.IRepository.Settings;
using XinjingDaily.Bot.Repository.Base;

namespace XinjingDaily.Bot.Repository.Settings;

/// <summary>
/// Bot 瀹炰緥閰嶇疆浠撳偍瀹炵幇
/// </summary>
[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
public class BotConfigRepository(ISqlSugarClient db) : RepositoryInt<BotConfig>(db), IBotConfigRepository
{
    /// <inheritdoc />
    public async Task<BotConfig?> QueryByBotIdAsync(int botId)
    {
        return await Queryable()
            .Where(x => x.BotId == botId)
            .FirstAsync()
            .ConfigureAwait(false);
    }
}
