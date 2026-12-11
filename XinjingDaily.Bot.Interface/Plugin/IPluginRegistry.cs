namespace XinjingDaily.Bot.Interface.Plugin;

/// <summary>
/// 插件注册表（v3 基础设施内核）
/// </summary>
public interface IPluginRegistry
{
    /// <summary>
    /// 注册插件
    /// </summary>
    /// <param name="pluginName">插件名称</param>
    /// <param name="version">插件版本（可空）</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注册成功返回 true</returns>
    Task<bool> Register(string pluginName, string? version, CancellationToken ct = default);

    /// <summary>
    /// 注销插件
    /// </summary>
    /// <param name="pluginName">插件名称</param>
    /// <param name="ct">取消令牌</param>
    /// <returns>注销成功返回 true</returns>
    Task<bool> Unregister(string pluginName, CancellationToken ct = default);

    /// <summary>
    /// 获取已注册插件名列表
    /// </summary>
    /// <returns>已注册的插件名称列表</returns>
    IReadOnlyList<string> List();
}
