using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.User;

/// <summary>
/// 鐢ㄦ埛淇℃伅 DTO
/// </summary>
public sealed record UserDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("telegramId")]
    public long TelegramId { get; set; }

    [JsonPropertyName("telegramName")]
    public string? TelegramName { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("fullName")]
    public string FullName => string.IsNullOrEmpty(LastName) ? FirstName ?? "" : $"{FirstName} {LastName}";

    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }

    [JsonPropertyName("exp")]
    public int Exp { get; set; }

    [JsonPropertyName("level")]
    public int Level { get; set; }

    [JsonPropertyName("points")]
    public int Points { get; set; }

    [JsonPropertyName("lastActiveAt")]
    public DateTime LastActiveAt { get; set; }

    [JsonPropertyName("isBan")]
    public bool IsBan { get; set; }

    [JsonPropertyName("isBot")]
    public bool IsBot { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
