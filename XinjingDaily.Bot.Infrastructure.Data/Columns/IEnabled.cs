namespace XinjingDaily.Bot.Infrastructure.Data.Columns;

/// <summary>
/// 是否启用
/// </summary>
public interface IEnabled
{
    /// <inheritdoc cref="IEnabled"/>
    bool IsEnabled { get; set; }
}
