using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Rank;

/// <summary>
/// 鎺掕姒?DTO
/// </summary>
public sealed record RankingDto
{
    [JsonPropertyName("rankingId")]
    public int RankingId { get; set; }

    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("rankingType")]
    public int RankingType { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("periodStart")]
    public DateTime PeriodStart { get; set; }

    [JsonPropertyName("periodEnd")]
    public DateTime PeriodEnd { get; set; }

    [JsonPropertyName("items")]
    public List<RankingItemDto> Items { get; set; } = [];

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// 鎺掕姒滄潯鐩?DTO
/// </summary>
public sealed record RankingItemDto
{
    [JsonPropertyName("postId")]
    public int PostId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("score")]
    public long Score { get; set; }

    [JsonPropertyName("rank")]
    public int Rank { get; set; }
}
