using XinjingDaily.Bot.App.Extensions;
using XinjingDaily.Bot.App.Loader;
using XinjingDaily.Bot.Infrastructure;


Console.WriteLine(Langs.Line);
Console.WriteLine(BuildInfo.Banner);
Console.WriteLine(Langs.Line);
Console.WriteLine("框架: {0}", BuildInfo.FrameworkName);
Console.WriteLine("版本: {0} {1} {2}", BuildInfo.Version, BuildInfo.Configuration, BuildInfo.Variant);
Console.WriteLine("作者: {0} {1}", BuildInfo.Author, BuildInfo.Company);
Console.WriteLine("版权: {0}", BuildInfo.Copyright);
Console.WriteLine("源码: {0}", BuildInfo.Repo);
Console.WriteLine(Langs.Line);
Console.WriteLine("欢迎使用 XinjingDaily.Bot");
Console.WriteLine(Langs.Line);
Console.WriteLine("欢迎订阅心惊报 https://t.me/xinjingdaily");
Console.WriteLine(Langs.Line);

#if !DEBUG
Thread.Sleep(2000);
#endif

var builder = WebApplication.CreateBuilder(args);

// 服务注册
var services = builder.Services;

var builtInModules = ModuleCatalog.BuiltIn;
var moduleLoader = new ModuleLoader(builtInModules);

var config = builder.AddCustomJsonFiles();   // 改成返回 IConfigurationRoot
moduleLoader.Configure(services, config);
moduleLoader.RegisterServices(services);
moduleLoader.RegisterConfigureServices(services, config);


var app = builder.Build();
await moduleLoader.InitializeAsync(app);

app.Run();
