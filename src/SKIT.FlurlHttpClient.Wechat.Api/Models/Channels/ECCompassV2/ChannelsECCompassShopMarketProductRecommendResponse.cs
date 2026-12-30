namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/market/product/recommend 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopMarketProductRecommendResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Rank
            {
                public static class Types
                {
                    public class ProductInfo : ChannelsECCompassShopProductCardSearchResponse.Types.Dimension.Types.ProductInfo
                    {
                        /// <summary>
                        /// 获取或设置所属小店名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("shop_name")]
                        [System.Text.Json.Serialization.JsonPropertyName("shop_name")]
                        public string? ShopName { get; set; }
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
                /// 获取或设置商品信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_info")]
                [System.Text.Json.Serialization.JsonPropertyName("product_info")]
                public Types.ProductInfo? ProductInfo { get; set; }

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
        /// 获取或设置商品榜单列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Rank>? RankList { get; set; }

        /// <summary>
        /// 获取或设置总数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("total")]
        [System.Text.Json.Serialization.JsonPropertyName("total")]
        public int Total { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
