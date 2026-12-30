namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/market/merchant/recommend 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopMarketMerchantRecommendResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Rank
            {
                public static class Types
                {
                    public class ShopInfo
                    {
                        /// <summary>
                        /// 获取或设置店铺 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("shop_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("shop_id")]
                        public string? ShopId { get; set; }

                        /// <summary>
                        /// 获取或设置店铺名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("shop_name")]
                        [System.Text.Json.Serialization.JsonPropertyName("shop_name")]
                        public string? ShopName { get; set; }

                        /// <summary>
                        /// 获取或设置店铺头像 URL。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("head_img_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("head_img_url")]
                        public string? HeadImageUrl { get; set; }
                    }

                    public class Metric
                    {
                        /// <summary>
                        /// 获取或设置曝光热度指数分桶。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("exposure_heat_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("exposure_heat_index")]
                        public string? ExposureHeatIndex { get; set; }

                        /// <summary>
                        /// 获取或设置成交热度指数分桶。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_heat_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_heat_index")]
                        public string? PayHeatIndex { get; set; }

                        /// <summary>
                        /// 获取或设置成交增长指数分桶。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_growth_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_growth_index")]
                        public string? PayGrowthIndex { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置榜单排名。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("rank_no")]
                [System.Text.Json.Serialization.JsonPropertyName("rank_no")]
                public int RankNumber { get; set; }

                /// <summary>
                /// 获取或设置店铺信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("shop_info")]
                [System.Text.Json.Serialization.JsonPropertyName("shop_info")]
                public Types.ShopInfo? ShopInfo { get; set; }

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
        /// 获取或设置商家榜单列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Rank>? RankList { get; set; }

        /// <summary>
        /// 获取或设置总数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("total")]
        [System.Text.Json.Serialization.JsonPropertyName("total")]
        public int TotalCount { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
