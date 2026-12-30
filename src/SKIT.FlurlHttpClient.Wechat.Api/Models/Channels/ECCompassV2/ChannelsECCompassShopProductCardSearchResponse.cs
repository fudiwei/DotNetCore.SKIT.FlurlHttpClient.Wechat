namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/product/card/search 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopProductCardSearchResponse : WechatApiResponse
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

                    public class Metric : ChannelsECCompassShopProductCardRecommendResponse.Types.Dimension.Types.Metric
                    {
                    }

                    public class SearchWordInfo
                    {
                        /// <summary>
                        /// 获取或设置搜索关键词。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("query")]
                        [System.Text.Json.Serialization.JsonPropertyName("query")]
                        public string? Query { get; set; }

                        /// <summary>
                        /// 获取或设置按默认排序的名次。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("rank_index")]
                        [System.Text.Json.Serialization.JsonPropertyName("rank_index")]
                        public int RankIndex { get; set; }
                    }

                    public class ProductInfo : ChannelsECCompassShopProductCardRecommendResponse.Types.Dimension.Types.ProductInfo
                    {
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
                /// 获取或设置搜索词信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("search_word_info")]
                [System.Text.Json.Serialization.JsonPropertyName("search_word_info")]
                public Types.SearchWordInfo? SearchWordInfo { get; set; }

                /// <summary>
                /// 获取或设置商品信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_info")]
                [System.Text.Json.Serialization.JsonPropertyName("product_info")]
                public Types.ProductInfo? ProductInfo { get; set; }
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
