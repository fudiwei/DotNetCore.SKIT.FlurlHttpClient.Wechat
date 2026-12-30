namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/live/analysis/get_v2 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopLiveAnalysisGetV2Response : WechatApiResponse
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
                        /// 获取或设置直播场次。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("live_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("live_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int LiveCount { get; set; }

                        /// <summary>
                        /// 获取或设置直播时长（单位：秒）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("live_duration")]
                        [System.Text.Json.Serialization.JsonPropertyName("live_duration")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long LiveDuration { get; set; }

                        /// <summary>
                        /// 获取或设置累计观看人次。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("watch_pv")]
                        [System.Text.Json.Serialization.JsonPropertyName("watch_pv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int WatchPV { get; set; }

                        /// <summary>
                        /// 获取或设置累计观看人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("watch_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("watch_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int WatchUV { get; set; }

                        /// <summary>
                        /// 获取或设置场均观看人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("watch_uv_per_live")]
                        [System.Text.Json.Serialization.JsonPropertyName("watch_uv_per_live")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal WatchUVPerLive { get; set; }

                        /// <summary>
                        /// 获取或设置最高在线人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("max_online_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("max_online_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int MaxOnlineUV { get; set; }

                        /// <summary>
                        /// 获取或设置平均在线人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("average_online_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("average_online_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal AverageOnlineUV { get; set; }

                        /// <summary>
                        /// 获取或设置新增关注人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("new_follow_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("new_follow_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int NewFollowUV { get; set; }

                        /// <summary>
                        /// 获取或设置成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMV { get; set; }

                        /// <summary>
                        /// 获取或设置场均成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv_per_live")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv_per_live")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMVPerLive { get; set; }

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
                        /// 获取或设置客单价（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv_per_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv_per_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMVPerUV { get; set; }

                        /// <summary>
                        /// 获取或设置退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long RefundGMV { get; set; }

                        /// <summary>
                        /// 获取或设置退款率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal RefundRatio { get; set; }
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
                /// 获取或设置账号信息。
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
