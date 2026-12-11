using System.Text.Json.Serialization;

namespace XinjingDaily.Bot.DTO.Badge;

/// <summary>
/// 寰界珷 DTO
/// </summary>
public sealed record BadgeDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("createAt")]
    public DateTime CreateAt { get; set; }

    [JsonPropertyName("modifyAt")]
    public DateTime ModifyAt { get; set; }
}
