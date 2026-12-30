namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/product/detail 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopProductDetailResponse : WechatApiResponse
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

                    public class Metric : ChannelsECCompassShopProductAnalysisResponse.Types.Dimension.Types.Metric
                    {
                        /// <summary>
                        /// 获取或设置品退率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("quality_refund_rate")]
                        [System.Text.Json.Serialization.JsonPropertyName("quality_refund_rate")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal QualityRefundRate { get; set; }

                        /// <summary>
                        /// 获取或设置纠纷率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("complaint_rate")]
                        [System.Text.Json.Serialization.JsonPropertyName("complaint_rate")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ComplaintRate { get; set; }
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
                    }

                    public class SkuInfo
                    {
                        /// <summary>
                        /// 获取或设置规格名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("sku_name")]
                        [System.Text.Json.Serialization.JsonPropertyName("sku_name")]
                        public string? SKUName { get; set; }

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
                        /// 获取或设置成交件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayProductCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayRefundGMV { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款订单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_order_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayRefundOrderCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayRefundProductCount { get; set; }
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

                /// <summary>
                /// 获取或设置规格信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_info")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_info")]
                public Types.SkuInfo? SkuInfo { get; set; }
            }

            public class ProductInfo : ChannelsECCompassShopProductAnalysisResponse.Types.Dimension.Types.ProductInfo
            {
            }

            public class DataStatus : ChannelsECCompassShopTransactionAnalysisResponse.Types.DataStatus
            {
            }
        }

        /// <summary>
        /// 获取或设置商品信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("product_info")]
        [System.Text.Json.Serialization.JsonPropertyName("product_info")]
        public Types.ProductInfo? ProductInfo { get; set; }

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
