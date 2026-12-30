namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/market/search/word 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopMarketSearchWordResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Rank
            {
                public static class Types
                {
                    public class Metric
                    {
                        /// <summary>
                        /// 获取或设置搜索词。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("query")]
                        [System.Text.Json.Serialization.JsonPropertyName("query")]
                        public string? Query { get; set; }

                        /// <summary>
                        /// 获取或设置搜索热度指数分桶。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("expose_uv_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("expose_uv_index")]
                        public string? ExposureUVIndex { get; set; }

                        /// <summary>
                        /// 获取或设置搜索增长指数分桶。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("expose_uv_growth_rate_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("expose_uv_growth_rate_index")]
                        public string? ExposureUVGrowthRateIndex { get; set; }

                        /// <summary>
                        /// 获取或设置商品点击率分桶。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("click_rate_bucket")]
                        [System.Text.Json.Serialization.JsonPropertyName("click_rate_bucket")]
                        public string? ClickRateBucket { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置榜单排名。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("rank_no")]
                [System.Text.Json.Serialization.JsonPropertyName("rank_no")]
                public int RankNumber { get; set; }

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
        /// 获取或设置搜索词榜单列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Rank>? List { get; set; }

        /// <summary>
        /// 获取或设置榜单总条数。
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
