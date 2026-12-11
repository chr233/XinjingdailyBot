using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Channel;

/// <summary>
/// 棰戦亾 DTO
/// </summary>
public sealed record ChannelDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("channelId")]
    public long ChannelId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("isEnabled")]
    public bool IsEnabled { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
