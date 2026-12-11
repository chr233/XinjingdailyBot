using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Chat;

/// <summary>
/// 浼氳瘽淇℃伅 DTO
/// </summary>
public sealed record ChatDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("telegramId")]
    public long TelegramId { get; set; }

    [JsonPropertyName("telegramName")]
    public string? TelegramName { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("isGroup")]
    public bool IsGroup { get; set; }

    [JsonPropertyName("isChannel")]
    public bool IsChannel { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
