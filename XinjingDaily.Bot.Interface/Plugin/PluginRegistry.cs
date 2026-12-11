using System.Collections.Concurrent;

namespace XinjingDaily.Bot.Interface.Plugin;

/// <summary>
/// 插件注册表空实现（v3 占位，待实现）
/// </summary>
[RegisterSingleton(Registration = RegistrationStrategy.ImplementedInterfaces)]
public sealed class PluginRegistry : IPluginRegistry
{
    private readonly ConcurrentDictionary<string, string?> _plugins = new();

    /// <summary>
    /// 注册插件
    /// </summary>
    /// <param name="pluginName">插件名称</param>
    /// <param name="version">插件版本（可空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册成功返回 true</returns>
    public Task<bool> Register(string pluginName, string? version, CancellationToken ct = default)
    {
        _plugins[pluginName] = version;
        return Task.FromResult(true);
    }

    /// <summary>
    /// 注销插件
    /// </summary>
    /// <param name="pluginName">插件名称</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注销成功返回 true</returns>
    public Task<bool> Unregister(string pluginName, CancellationToken ct = default)
    {
        return Task.FromResult(_plugins.TryRemove(pluginName, out _));
    }

    /// <summary>
    /// 获取已注册插件名列表
    /// </summary>
    /// <returns>已注册的插件名称列表</returns>
    public IReadOnlyList<string> List()
    {
        return _plugins.Keys.ToList();
    }
}
