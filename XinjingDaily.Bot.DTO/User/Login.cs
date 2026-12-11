using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.User;

/// <summary>
/// 鐧诲綍璇锋眰
/// </summary>
public sealed record LoginRequest
{
    [JsonPropertyName("telegramId")]
    public long TelegramId { get; set; }

    [JsonPropertyName("signature")]
    public string Signature { get; set; } = "";

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }
}

/// <summary>
/// 鐧诲綍鍝嶅簲
/// </summary>
public sealed record LoginResponse
{
    [JsonPropertyName("token")]
    public string Token { get; set; } = "";

    [JsonPropertyName("expiresAt")]
    public DateTime ExpiresAt { get; set; }

    [JsonPropertyName("user")]
    public UserDto? User { get; set; }
}
