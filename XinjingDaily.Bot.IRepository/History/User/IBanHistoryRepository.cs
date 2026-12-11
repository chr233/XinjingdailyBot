// 注：本文件名为 IBanHistoryRepository.cs 但内容声明 IUserInfoHistoryRepository，与 History\Operate\IBanHistoryRepository.cs 文件名重复造成混淆。
// v3 重构将用户历史功能下线重构，接口暂时注释保留参考（实现 UserInfoHistoryRepository.cs 与 UserService 引用处同步注释）。
//using XinjingDaily.Bot.Entry.Entries.History.User;
//using XinjingDaily.Bot.Entry.Entries.Users;
//using XinjingDaily.Bot.IRepository.Base;

//namespace XinjingDaily.Bot.IRepository.History.User;

///// <summary>
///// 封禁历史仓储接口
///// </summary>
//public interface IUserInfoHistoryRepository : IRepositoryInt<UserInfoHistory>
//{
//    Task CreateHistoryAsync(UserInfo user, bool nickChanged, bool telegramNameChanged);
//}
