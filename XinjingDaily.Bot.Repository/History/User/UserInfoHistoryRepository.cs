// 注：v3 重构废弃实现 —— 对应接口 IUserInfoHistoryRepository 已注释（见 IRepository\History\User\IBanHistoryRepository.cs），
// 用户历史功能下线重构，本实现整类注释保留参考。
//using SqlSugar;
//using XinjingDaily.Bot.Entry.Entries.History.User;
//using XinjingDaily.Bot.Entry.Entries.Users;
//using XinjingDaily.Bot.IRepository.History.User;
//using XinjingDaily.Bot.Repository.Base;

//namespace XinjingDaily.Bot.Repository.History.User;

///// <summary>
///// 封禁历史仓储实现
///// </summary>
//[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
//public class UserInfoHistoryRepository(ISqlSugarClient _db) : RepositoryInt<UserInfoHistory>(_db), IUserInfoHistoryRepository
//{
//    public async Task CreateHistoryAsync(UserInfo user, bool nickChanged, bool telegramNameChanged)
//    {
//        var history = new UserInfoHistory {
//            UserId = user.Id,
//            FirstName = nickChanged ? user.FirstName : null,
//            LastName = nickChanged ? user.LastName : null,
//            IsNickChanged = nickChanged,
//            TelegramName = telegramNameChanged ? user.TelegramName : null,
//            IsTelegramNameChanged = telegramNameChanged,
//            CreateAt = DateTime.UtcNow
//        };

//        await Insertable(history)
//            .ExecuteCommandAsync()
//            .ConfigureAwait(false);
//    }
//}
