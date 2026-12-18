using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using XinjingDaily.Bot.System.ScheduleJob.Configs;

namespace XinjingDaily.Bot.System.ScheduleJob.Extensions;

/// <summary>
/// Telegram扩展
/// </summary>
public static class QuartzExtension
{
    private static readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();

    extension(IServiceCollection services)
    {
        /// <summary>
        /// 注册定时任务
        /// </summary>
        /// <param name="configuration"></param>
        public void AddQuartzSetup(IConfiguration configuration)
        {
            var scheduleConfig = configuration.Get<ScheduleConfig>();
            var cron = scheduleConfig?.Cron ?? [];

            services.Configure<QuartzOptions>(options => {
                options.Scheduling.IgnoreDuplicates = true;
                //options.Scheduling.OverWriteExistingData = true;
            });

            //services.AddQuartz(qz => {

            //    _logger.Debug("===== 注册定时任务 =====");

            //    uint count = 0;
            //    foreach (var jobType in tasks)
            //    {
            //        var jobAttribute = jobType.GetCustomAttribute<ScheduleAttribute>();
            //        if (jobAttribute != null)
            //        {
            //            var group = jobAttribute.Schedule ?? "DEFAULT";
            //            var jobKey = new JobKey(jobType.Name, group);
            //            var tiggerKey = new TriggerKey(jobType.Name + "-Tigger", group);

            //            var schedule = cron.GetValueOrDefault(jobType.Name, jobAttribute.Schedule)!;

            //            try
            //            {
            //                qz.AddJob(jobType, jobKey, opts => opts.WithIdentity(jobKey));
            //                qz.AddTrigger(opts => opts
            //                    .ForJob(jobKey)
            //                    .WithIdentity(tiggerKey)
            //                    .WithCronSchedule(schedule)
            //                );

            //                _logger.Debug("[{schedule}] - {jobType} 注册成功", schedule, jobType);
            //                count++;
            //            }
            //            catch (Exception ex)
            //            {
            //                _logger.Error(ex, "[{schedule}] - {jobType} 注册失败", schedule, jobType);
            //            }
            //        }
            //    }
            //    _logger.Debug($"===== 注册了 {count} 定时任务 =====");
            //});

            //services.AddQuartzServer(op => {
            //    op.StartDelay = TimeSpan.FromSeconds(10);
            //    op.AwaitApplicationStarted = true;
            //    op.WaitForJobsToComplete = true;
            //});
        }
    }
}