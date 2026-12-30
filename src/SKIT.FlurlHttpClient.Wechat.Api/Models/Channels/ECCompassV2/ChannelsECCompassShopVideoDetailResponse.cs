namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/video/detail 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopVideoDetailResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Dimension
            {
                public static class Types
                {
                    public class Axis : ChannelsECCompassShopTransactionAnalysisResponse.Types.Dimension.Types.Axis
                    {
                    }

                    public class Metric
                    {
                        /// <summary>
                        /// 获取或设置短视频播放量。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_play_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_play_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int FeedPlayCount { get; set; }

                        /// <summary>
                        /// 获取或设置短视频点赞数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_like_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_like_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int FeedLikeCount { get; set; }

                        /// <summary>
                        /// 获取或设置商品曝光次数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_expose_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_expose_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductExposeCount { get; set; }

                        /// <summary>
                        /// 获取或设置商品点击次数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductClickCount { get; set; }

                        /// <summary>
                        /// 获取或设置曝光点击率（单位：百分数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("expose_click_rate")]
                        [System.Text.Json.Serialization.JsonPropertyName("expose_click_rate")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ExposeClickRate { get; set; }

                        /// <summary>
                        /// 获取或设置点击成交率（单位：百分数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("click_pay_rate")]
                        [System.Text.Json.Serialization.JsonPropertyName("click_pay_rate")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ClickPayRate { get; set; }

                        /// <summary>
                        /// 获取或设置成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMV { get; set; }

                        /// <summary>
                        /// 获取或设置成交订单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_order_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayOrderCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayUV { get; set; }

                        /// <summary>
                        /// 获取或设置千次观看成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("gpm")]
                        [System.Text.Json.Serialization.JsonPropertyName("gpm")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long GPM { get; set; }
                    }

                    public class VideoInfo
                    {
                        /// <summary>
                        /// 获取或设置短视频标题。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("video_title")]
                        [System.Text.Json.Serialization.JsonPropertyName("video_title")]
                        public string? VideoTitle { get; set; }

                        /// <summary>
                        /// 获取或设置视频开始（发布）时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("start_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("start_time")]
                        public long StartTimestamp { get; set; }

                        /// <summary>
                        /// 获取或设置视频结束时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("end_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("end_time")]
                        public long EndTimestamp { get; set; }

                        /// <summary>
                        /// 获取或设置短视频封面链接。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cover_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("cover_url")]
                        public string? CoverUrl { get; set; }

                        /// <summary>
                        /// 获取或设置短视频 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("video_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("video_id")]
                        public string? VideoId { get; set; }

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

                        /// <summary>
                        /// 获取或设置发布者视频号头像 URL。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("head_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("head_url")]
                        public string? FinderHeadImageUrl { get; set; }

                        /// <summary>
                        /// 获取或设置视频状态。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("video_status")]
                        [System.Text.Json.Serialization.JsonPropertyName("video_status")]
                        public int VideoStatus { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置维度坐标列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("axis")]
                [System.Text.Json.Serialization.JsonPropertyName("axis")]
                public List<Types.Axis>? AxisList { get; set; }

                /// <summary>
                /// 获取或设置指标数据。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("metric")]
                [System.Text.Json.Serialization.JsonPropertyName("metric")]
                public Types.Metric? Metric { get; set; }

                /// <summary>
                /// 获取或设置短视频信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("video_info")]
                [System.Text.Json.Serialization.JsonPropertyName("video_info")]
                public Types.VideoInfo? VideoInfo { get; set; }
            }

            public class DataStatus : ChannelsECCompassShopTransactionAnalysisResponse.Types.DataStatus
            {
            }
        }

        /// <summary>
        /// 获取或设置维度数据列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("dimension_list")]
        [System.Text.Json.Serialization.JsonPropertyName("dimension_list")]
        public List<Types.Dimension>? DimensionList { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
