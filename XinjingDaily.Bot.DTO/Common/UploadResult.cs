using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Common;

/// <summary>
/// 涓婁紶缁撴灉
/// </summary>
public sealed record UploadResult
{
    [JsonPropertyName("fileName")]
    public string FileName { get; set; } = "";

    [JsonPropertyName("filePath")]
    public string FilePath { get; set; } = "";

    [JsonPropertyName("fileSize")]
    public long FileSize { get; set; }

    [JsonPropertyName("uploadAt")]
    public DateTime UploadAt { get; set; }
}
