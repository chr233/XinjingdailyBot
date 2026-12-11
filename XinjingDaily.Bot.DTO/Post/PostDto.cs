using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Post;

/// <summary>
/// 鎶曠淇℃伅 DTO
/// </summary>
public sealed record PostDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("originChatId")]
    public long OriginChatId { get; set; }

    [JsonPropertyName("originMessageIds")]
    public List<long> OriginMessageIds { get; set; } = [];

    [JsonPropertyName("reviewChatId")]
    public long ReviewChatId { get; set; }

    [JsonPropertyName("reviewMessageId")]
    public long ReviewMessageId { get; set; }

    [JsonPropertyName("publicMessageIds")]
    public List<long> PublicMessageIds { get; set; } = [];

    [JsonPropertyName("isDirectPost")]
    public bool IsDirectPost { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; } = "";

    [JsonPropertyName("rawText")]
    public string RawText { get; set; } = "";

    [JsonPropertyName("forwardChannelId")]
    public long ForwardChannelId { get; set; }

    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("postType")]
    public int PostType { get; set; }

    [JsonPropertyName("hasSpoiler")]
    public bool HasSpoiler { get; set; }

    [JsonPropertyName("rejectReason")]
    public string RejectReason { get; set; } = "";

    [JsonPropertyName("posterUId")]
    public long PosterUId { get; set; }

    [JsonPropertyName("reviewerUId")]
    public long ReviewerUId { get; set; }

    [JsonPropertyName("channelId")]
    public int? ChannelId { get; set; }

    [JsonPropertyName("publishAt")]
    public DateTime? PublishAt { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }

    [JsonPropertyName("media")]
    public List<PostMediaDto> Media { get; set; } = [];

    [JsonPropertyName("channels")]
    public List<PostChannelsDto>? Channels { get; set; }
}

/// <summary>
/// 鎶曠濯掍綋 DTO
/// </summary>
public sealed record PostMediaDto
{
    [JsonPropertyName("messageId")]
    public long MessageId { get; set; }

    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("fileId")]
    public string FileId { get; set; } = "";

    [JsonPropertyName("caption")]
    public string? Caption { get; set; }

    [JsonPropertyName("isSpoiler")]
    public bool IsSpoiler { get; set; }
}

/// <summary>
/// 鎶曠棰戦亾鍏宠仈 DTO
/// </summary>
public sealed record PostChannelsDto
{
    [JsonPropertyName("postId")]
    public int PostId { get; set; }

    [JsonPropertyName("channelId")]
    public int ChannelId { get; set; }

    [JsonPropertyName("channelName")]
    public string? ChannelName { get; set; }

    [JsonPropertyName("channelTitle")]
    public string? ChannelTitle { get; set; }

    [JsonPropertyName("publicMessageId")]
    public long PublicMessageId { get; set; }

    [JsonPropertyName("isPrimary")]
    public bool IsPrimary { get; set; }
}

/// <summary>
/// 鎶曠缁熻 DTO
/// </summary>
public sealed record PostStatsDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("channelId")]
    public int ChannelId { get; set; }

    [JsonPropertyName("channelMessageId")]
    public long ChannelMessageId { get; set; }

    [JsonPropertyName("viewCount")]
    public int ViewCount { get; set; }

    [JsonPropertyName("reactionCount")]
    public int ReactionCount { get; set; }

    [JsonPropertyName("positiveReactionRate")]
    public int PositiveReactionRate { get; set; }

    [JsonPropertyName("replyCount")]
    public int ReplyCount { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
