using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Shop;

/// <summary>
/// 鍟嗗簵鐗╁搧 DTO
/// </summary>
public sealed record ShopItemDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("badgeId")]
    public int BadgeId { get; set; }

    [JsonPropertyName("requiredCoins")]
    public int RequiredCoins { get; set; }

    [JsonPropertyName("isOnShelf")]
    public bool IsOnShelf { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
