namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/live/detail 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopLiveDetailResponse : WechatApiResponse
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
                        /// 获取或设置最高在线人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("max_online_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("max_online_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int MaxOnlineUV { get; set; }

                        /// <summary>
                        /// 获取或设置人均观看时长（单位：秒）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("avg_watch_seconds")]
                        [System.Text.Json.Serialization.JsonPropertyName("avg_watch_seconds")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal AverageWatchSeconds { get; set; }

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
                        /// 获取或设置千次看播成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("gmv_per_thousand_watch")]
                        [System.Text.Json.Serialization.JsonPropertyName("gmv_per_thousand_watch")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long GMVPerThousandWatch { get; set; }

                        /// <summary>
                        /// 获取或设置退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long RefundGMV { get; set; }
                    }

                    public class LiveInfo
                    {
                        /// <summary>
                        /// 获取或设置直播 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("live_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("live_id")]
                        public string? LiveId { get; set; }

                        /// <summary>
                        /// 获取或设置直播间标题。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("live_title")]
                        [System.Text.Json.Serialization.JsonPropertyName("live_title")]
                        public string? LiveTitle { get; set; }

                        /// <summary>
                        /// 获取或设置直播间封面链接。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cover_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("cover_url")]
                        public string? CoverUrl { get; set; }

                        /// <summary>
                        /// 获取或设置开播时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("start_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("start_time")]
                        public long StartTimestamp { get; set; }

                        /// <summary>
                        /// 获取或设置结束时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("end_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("end_time")]
                        public long EndTimestamp { get; set; }

                        /// <summary>
                        /// 获取或设置主播视频号原始 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("finder_username")]
                        [System.Text.Json.Serialization.JsonPropertyName("finder_username")]
                        public string? FinderUsername { get; set; }

                        /// <summary>
                        /// 获取或设置主播视频号昵称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("nickname")]
                        [System.Text.Json.Serialization.JsonPropertyName("nickname")]
                        public string? FinderNickname { get; set; }

                        /// <summary>
                        /// 获取或设置主播视频号头像 URL。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("head_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("head_url")]
                        public string? FinderHeadImageUrl { get; set; }

                        /// <summary>
                        /// 获取或设置直播状态。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("live_status")]
                        [System.Text.Json.Serialization.JsonPropertyName("live_status")]
                        public int LiveStatus { get; set; }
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
                /// 获取或设置直播信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("live_info")]
                [System.Text.Json.Serialization.JsonPropertyName("live_info")]
                public Types.LiveInfo? LiveInfo { get; set; }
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
