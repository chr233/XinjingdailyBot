using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Ads;

/// <summary>
/// 骞垮憡鎶曟斁 DTO
/// </summary>
public sealed record AdvertiseDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("botId")]
    public int BotId { get; set; }

    [JsonPropertyName("enable")]
    public bool Enable { get; set; }

    [JsonPropertyName("postId")]
    public int PostId { get; set; }

    [JsonPropertyName("isPinTop")]
    public bool IsPinTop { get; set; }

    [JsonPropertyName("isPinBottom")]
    public bool IsPinBottom { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("autoDelete")]
    public bool AutoDelete { get; set; }

    [JsonPropertyName("link1")]
    public string? Link1 { get; set; }

    [JsonPropertyName("link2")]
    public string? Link2 { get; set; }

    [JsonPropertyName("link3")]
    public string? Link3 { get; set; }

    [JsonPropertyName("link4")]
    public string? Link4 { get; set; }

    [JsonPropertyName("link5")]
    public string? Link5 { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("expiredAt")]
    public DateTime ExpiredAt { get; set; }
}

/// <summary>
/// 骞垮憡鍐呭璇锋眰
/// </summary>
public sealed record AdContentRequest
{
    [JsonPropertyName("adPlanId")]
    public int AdPlanId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("content")]
    public string Content { get; set; } = "";

    [JsonPropertyName("mediaUrl")]
    public string? MediaUrl { get; set; }

    [JsonPropertyName("isEnabled")]
    public bool IsEnabled { get; set; }
}
