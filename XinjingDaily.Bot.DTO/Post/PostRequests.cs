using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Post;

/// <summary>
/// 鎶曠璇锋眰
/// </summary>
public sealed record CreatePostRequest
{
    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; } = "";

    [JsonPropertyName("media")]
    public List<PostMediaDto> Media { get; set; } = [];

    [JsonPropertyName("hasSpoiler")]
    public bool HasSpoiler { get; set; }

    [JsonPropertyName("channelIds")]
    public List<int>? ChannelIds { get; set; }
}

/// <summary>
/// 瀹℃牳璇锋眰
/// </summary>
public sealed record ApproveRequest
{
    [JsonPropertyName("postId")]
    public int PostId { get; set; }

    [JsonPropertyName("approve")]
    public bool Approve { get; set; }

    [JsonPropertyName("rejectReason")]
    public string? RejectReason { get; set; }

    [JsonPropertyName("channelIds")]
    public List<int>? ChannelIds { get; set; }
}
