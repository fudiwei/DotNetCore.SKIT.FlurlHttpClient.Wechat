namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/video/insight 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopVideoInsightResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Rank
            {
                public static class Types
                {
                    public class VideoInfo
                    {
                        /// <summary>
                        /// 获取或设置短视频 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_id")]
                        public string? FeedId { get; set; }

                        /// <summary>
                        /// 获取或设置短视频标题。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_title")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_title")]
                        public string? FeedTitle { get; set; }

                        /// <summary>
                        /// 获取或设置短视频封面链接。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cover_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("cover_url")]
                        public string? CoverUrl { get; set; }

                        /// <summary>
                        /// 获取或设置发布时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("publish_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("publish_time")]
                        public long PublishTimestamp { get; set; }

                        /// <summary>
                        /// 获取或设置发布者视频号原始 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("finder_username")]
                        [System.Text.Json.Serialization.JsonPropertyName("finder_username")]
                        public string? FinderUsername { get; set; }

                        /// <summary>
                        /// 获取或设置发布者视频号昵称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("nickname")]
                        [System.Text.Json.Serialization.JsonPropertyName("nickname")]
                        public string? FinderNickname { get; set; }
                    }

                    public class Metric
                    {
                        /// <summary>
                        /// 获取或设置观看热度指数（分桶）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("watch_heat_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("watch_heat_index")]
                        public string? WatchHeatIndex { get; set; }

                        /// <summary>
                        /// 获取或设置成交热度指数（分桶）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_heat_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_heat_index")]
                        public string? PayHeatIndex { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置榜单排名。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("rank_no")]
                [System.Text.Json.Serialization.JsonPropertyName("rank_no")]
                public int RankNumber { get; set; }

                /// <summary>
                /// 获取或设置短视频信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("video_info")]
                [System.Text.Json.Serialization.JsonPropertyName("video_info")]
                public Types.VideoInfo? VideoInfo { get; set; }

                /// <summary>
                /// 获取或设置榜单指标。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("metric")]
                [System.Text.Json.Serialization.JsonPropertyName("metric")]
                public Types.Metric? Metric { get; set; }
            }

            public class DataStatus : ChannelsECCompassShopTransactionAnalysisResponse.Types.DataStatus
            {
            }
        }

        /// <summary>
        /// 获取或设置榜单列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Rank>? RankList { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
