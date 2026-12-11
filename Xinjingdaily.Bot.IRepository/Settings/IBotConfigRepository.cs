using XinjingDaily.Bot.Entry.Entries.Settings;
using XinjingDaily.Bot.IRepository.Base;

namespace XinjingDaily.Bot.IRepository.Settings;

/// <summary>
/// Bot 瀹炰緥閰嶇疆浠撳偍鎺ュ彛
/// </summary>
public interface IBotConfigRepository : IRepositoryInt<BotConfig>
{
    /// <summary>
    /// 鎸?Bot 瀹炰緥 ID 鏌ヨ閰嶇疆
    /// </summary>
    Task<BotConfig?> QueryByBotIdAsync(int botId);
}
