using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Settings;

/// <summary>
/// 鍙嶉璁剧疆 DTO
/// </summary>
public sealed record FeedbackSettingsDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("reactionLimit")]
    public int ReactionLimit { get; set; }

    [JsonPropertyName("scoreWeights")]
    public Dictionary<string, int> ScoreWeights { get; set; } = [];

    [JsonPropertyName("isEnabled")]
    public bool IsEnabled { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
