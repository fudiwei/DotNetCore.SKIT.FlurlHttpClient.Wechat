namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/product/card/recommend 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopProductCardRecommendResponse : WechatApiResponse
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
                        /// 获取或设置曝光次数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_view_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_view_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductViewCount { get; set; }

                        /// <summary>
                        /// 获取或设置曝光人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_view_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_view_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductViewUV { get; set; }

                        /// <summary>
                        /// 获取或设置点击次数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductClickCount { get; set; }

                        /// <summary>
                        /// 获取或设置点击人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductClickUV { get; set; }

                        /// <summary>
                        /// 获取或设置曝光点击率（次数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_view_to_click_cnt_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_view_to_click_cnt_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ProductViewToClickCountRatio { get; set; }

                        /// <summary>
                        /// 获取或设置曝光点击率（人数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_view_to_click_uv_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_view_to_click_uv_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ProductViewToClickUVRatio { get; set; }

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
                        /// 获取或设置成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMV { get; set; }

                        /// <summary>
                        /// 获取或设置成交件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayProductCount { get; set; }

                        /// <summary>
                        /// 获取或设置点击成交率（人数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_to_pay_uv_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_to_pay_uv_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ProductClickToPayUVRatio { get; set; }

                        /// <summary>
                        /// 获取或设置点击成交率（次数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_to_pay_cnt_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_to_pay_cnt_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ProductClickToPayCountRatio { get; set; }

                        /// <summary>
                        /// 获取或设置动销商品数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_product_id_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_product_id_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayProductIdCount { get; set; }
                    }

                    public class ProductInfo : ChannelsECCompassShopProductAnalysisResponse.Types.Dimension.Types.ProductInfo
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
        public int Total { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
