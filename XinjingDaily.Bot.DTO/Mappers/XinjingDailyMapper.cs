using Riok.Mapperly.Abstractions;
using XinjingDaily.Bot.DTO.Ads;
using XinjingDaily.Bot.DTO.Badge;
using XinjingDaily.Bot.DTO.Channel;
using XinjingDaily.Bot.DTO.Chat;
using XinjingDaily.Bot.DTO.Post;
using XinjingDaily.Bot.DTO.Rank;
using XinjingDaily.Bot.DTO.Settings;
using XinjingDaily.Bot.DTO.Shop;
using XinjingDaily.Bot.DTO.User;
using XinjingDaily.Bot.Entry.Entries.Ads;
using XinjingDaily.Bot.Entry.Entries.Chat;
using XinjingDaily.Bot.Entry.Entries.Posts;
using XinjingDaily.Bot.Entry.Entries.Settings;
using XinjingDaily.Bot.Entry.Entries.User.Shop;
using XinjingDaily.Bot.Entry.Entries.Users;

namespace XinjingDaily.Bot.DTO.Mappers;

/// <summary>
/// 瀹炰綋鍒?DTO 鐨勬槧灏勫櫒
/// </summary>
[Mapper]
public static partial class XinjingDailyMapper
{
    /// <summary>
    /// UserInfo -> UserDto
    /// </summary>
    public static partial UserDto UserToDto(UserInfo user);

    /// <summary>
    /// ChatInfo -> ChatDto
    /// </summary>
    public static partial ChatDto ChatToDto(ChatInfo chat);

    /// <summary>
    /// Channel -> ChannelDto
    /// </summary>
    public static partial ChannelDto ChannelToDto(global::XinjingDaily.Bot.Entry.Entries.Channel.Channel channel);

    /// <summary>
    /// Advertise -> AdvertiseDto
    /// </summary>
    public static partial AdvertiseDto AdvertiseToDto(Advertise advertise);

    /// <summary>
    /// ShopItem -> ShopItemDto
    /// </summary>
    public static partial ShopItemDto ShopItemToDto(ShopItem shopItem);

    /// <summary>
    /// Badge -> BadgeDto
    /// </summary>
    public static partial BadgeDto BadgeToDto(global::XinjingDaily.Bot.Entry.Entries.User.Badge.Badge badge);

    /// <summary>
    /// PostStat -> PostStatsDto
    /// </summary>
    public static partial PostStatsDto PostStatToDto(PostStat postStat);

    /// <summary>
    /// PostChannel -> PostChannelsDto
    /// </summary>
    public static partial PostChannelsDto PostChannelToDto(PostChannel postChannel);

    /// <summary>
    /// Ranking -> RankingDto
    /// </summary>
    public static partial RankingDto RankingToDto(Ranking ranking);

    /// <summary>
    /// RankingItem -> RankingItemDto
    /// </summary>
    public static partial RankingItemDto RankingItemToDto(RankingItem rankingItem);

    /// <summary>
    /// FeedbackSetting -> FeedbackSettingsDto
    /// </summary>
    public static partial FeedbackSettingsDto FeedbackSettingToDto(FeedbackSetting feedbackSetting);

    /// <summary>
    /// 鎶曠鍒?DTO锛堝獟浣撳垪琛ㄧ敱璋冪敤鏂逛紶鍏ワ級
    /// </summary>
    public static PostDto PostToDto(PostInfo post, List<PostAttachment> attachments)
    {
        var dto = new PostDto
        {
            Id = post.Id,
            BotId = post.BotId,
            OriginChatId = post.OriginChatId,
            OriginMessageIds = post.OriginMessageIds,
            ReviewChatId = post.ReviewChatId,
            ReviewMessageId = post.ReviewMessageId,
            PublicMessageIds = post.PublicMessageIds,
            IsDirectPost = post.IsDirectPost,
            Text = post.Text,
            RawText = post.RawText,
            ForwardChannelId = post.ForwardChannelId,
            Status = (int)post.Status,
            PostType = (int)post.PostType,
            HasSpoiler = post.HasSpoiler,
            RejectReason = post.RejectReason,
            PosterUId = post.PosterUId,
            ReviewerUId = post.ReviewerUId,
            ChannelId = post.ChannelId,
            PublishAt = post.PublishAt,
            CreateAt = post.CreateAt,
            ModifyAt = post.ModifyAt,
            Media = attachments.Select(a => new PostMediaDto
            {
                MessageId = a.Id,
                Type = (int)a.Type,
                FileId = a.FileId ?? "",
                Caption = a.FileName,
                IsSpoiler = post.HasSpoiler,
            }).ToList(),
        };
        return dto;
    }
}
