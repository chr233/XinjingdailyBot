namespace XinjingDaily.Bot.Infrastructure.Context;

/// <summary>
/// Context 惰性加载 / 写入缓冲存储类
/// 读取时惰性从 Redis/DB 加载，修改后延迟写回（IsDirty 标记，由 Service 统一 Save）
/// </summary>
public sealed class LazyContextStore
{
    private readonly Func<Task<ContextRedisDto>> _loader;
    private readonly object _lock = new();

    private ContextRedisDto? _dto;
    private bool _loaded;
    private bool _dirty;

    /// <summary>构造惰性存储</summary>
    public LazyContextStore(Func<Task<ContextRedisDto>> loader)
    {
        _loader = loader;
    }

    /// <summary>是否存在待写回脏数据</summary>
    public bool IsDirty
    {
        get { lock (_lock) return _dirty; }
    }

    /// <summary>是否已加载</summary>
    public bool IsLoaded
    {
        get { lock (_lock) return _loaded; }
    }

    /// <summary>
    /// 惰性加载 DTO（首次调用触发 loader，后续复用缓存）
    /// </summary>
    public async Task<ContextRedisDto> LoadAsync()
    {
        lock (_lock)
        {
            if (_loaded)
            {
                return _dto!;
            }
        }

        var dto = await _loader().ConfigureAwait(false);
        lock (_lock)
        {
            _dto = dto;
            _loaded = true;
        }
        return dto;
    }

    /// <summary>
    /// 导出当前 DTO（未加载时返回 null；同步方法，供 Save 流程判断使用）
    /// </summary>
    public ContextRedisDto? ExportDto()
    {
        lock (_lock)
        {
            return _loaded ? _dto : null;
        }
    }

    /// <summary>标记有修改，等待写回</summary>
    public void MarkDirty()
    {
        lock (_lock)
        {
            _dirty = true;
        }
    }

    /// <summary>标记已写回</summary>
    public void MarkClean()
    {
        lock (_lock)
        {
            _dirty = false;
        }
    }
}
