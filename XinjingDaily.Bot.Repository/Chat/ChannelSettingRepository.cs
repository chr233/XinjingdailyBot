// 注：v3 重构废弃实现 —— ChannelSettingRepository 与 SourceChannelSettingRepository 同时实现 ISourceChannelSettingRepository 造成重复注册。
// 保留 SourceChannelSettingRepository（与接口/实体命名一致），本实现整类注释保留参考。
//using SqlSugar;
//using XinjingDaily.Bot.Entry.Entries.Channel;
//using XinjingDaily.Bot.IRepository.Channel;
//using XinjingDaily.Bot.Repository.Base;

//namespace XinjingDaily.Bot.Repository.Channel;

///// <summary>
///// 频道设置仓储实现
///// </summary>
///// <remarks>
///// 构造函数
///// </remarks>
///// <param name="db"></param>
//[RegisterScoped(Registration = RegistrationStrategy.ImplementedInterfaces)]
//public class ChannelSettingRepository(ISqlSugarClient db) : RepositoryInt<SourceChannelSetting>(db), ISourceChannelSettingRepository
//{
//}
