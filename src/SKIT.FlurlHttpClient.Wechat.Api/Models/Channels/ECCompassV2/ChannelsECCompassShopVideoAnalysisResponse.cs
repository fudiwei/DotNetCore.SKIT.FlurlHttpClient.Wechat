namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/video/analysis 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopVideoAnalysisResponse : WechatApiResponse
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
                        /// 获取或设置成交短视频条数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int FeedCount { get; set; }

                        /// <summary>
                        /// 获取或设置发布短视频条数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_publish_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_publish_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int FeedPublishCount { get; set; }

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
                        /// 获取或设置短视频关注数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_follow_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_follow_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int FeedFollowCount { get; set; }

                        /// <summary>
                        /// 获取或设置短视频评论数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("feed_comment_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("feed_comment_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int FeedCommentCount { get; set; }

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

                        /// <summary>
                        /// 获取或设置成交退款率（单位：百分数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_rate")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_rate")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal RefundRate { get; set; }
                    }

                    public class AccountInfo
                    {
                        /// <summary>
                        /// 获取或设置账号 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("account_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("account_id")]
                        public string? AccountId { get; set; }

                        /// <summary>
                        /// 获取或设置账号昵称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("nickname")]
                        [System.Text.Json.Serialization.JsonPropertyName("nickname")]
                        public string? Nickname { get; set; }

                        /// <summary>
                        /// 获取或设置账号头像 URL。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("head_img_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("head_img_url")]
                        public string? HeadImageUrl { get; set; }

                        /// <summary>
                        /// 获取或设置账号类型。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("account_type")]
                        [System.Text.Json.Serialization.JsonPropertyName("account_type")]
                        public int AccountType { get; set; }

                        /// <summary>
                        /// 获取或设置所属行业。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("industry")]
                        [System.Text.Json.Serialization.JsonPropertyName("industry")]
                        public string? Industry { get; set; }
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
                /// 获取或设置短视频账号信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("account_info")]
                [System.Text.Json.Serialization.JsonPropertyName("account_info")]
                public Types.AccountInfo? AccountInfo { get; set; }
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
