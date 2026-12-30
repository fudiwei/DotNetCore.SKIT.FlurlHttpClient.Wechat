namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/supplier/product/auditfree 接口的请求。</para>
    /// </summary>
    public class ChannelsECSupplierProductAuditFreeRequest : WechatApiRequest, IInferable<ChannelsECSupplierProductAuditFreeRequest, ChannelsECSupplierProductAuditFreeResponse>
    {
        public static class Types
        {
            public class SKU
            {
                public static class Types
                {
                    public class PriceInfo : ChannelsECSupplierProductAddRequest.Types.SKU.Types.PriceInfo
                    {
                    }

                    public class StockDiff : ChannelsECProductAuditFreeRequest.Types.SKU.Types.StockInfo
                    {
                    }
                }

                /// <summary>
                /// 获取或设置 SKU ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_id")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                public long SKUId { get; set; }

                /// <summary>
                /// 获取或设置 SKU 编码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_code")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_code")]
                public string? SKUCode { get; set; }

                /// <summary>
                /// 获取或设置库存增减信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("stock_diff")]
                [System.Text.Json.Serialization.JsonPropertyName("stock_diff")]
                public Types.StockDiff? StockDiff { get; set; }

                /// <summary>
                /// 获取或设置价格信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("price_info")]
                [System.Text.Json.Serialization.JsonPropertyName("price_info")]
                public Types.PriceInfo? PriceInfo { get; set; }

                /// <summary>
                /// 获取或设置是否删除。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_delete")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("is_delete")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool? IsDeleted { get; set; }

                /// <summary>
                /// 获取或设置 SKU 状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int? Status { get; set; }
            }

            public class Express : ChannelsECSupplierProductAddRequest.Types.Express
            {
            }

            public class ExtraService : ChannelsECSupplierProductAddRequest.Types.ExtraService
            {
            }

            public class Aftersale : ChannelsECSupplierProductAddRequest.Types.Aftersale
            {
            }
        }

        /// <summary>
        /// 获取或设置货品 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("product_id")]
        [System.Text.Json.Serialization.JsonPropertyName("product_id")]
        public long ProductId { get; set; }

        /// <summary>
        /// 获取或设置货品编码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("spu_code")]
        [System.Text.Json.Serialization.JsonPropertyName("spu_code")]
        public string? SPUCode { get; set; }

        /// <summary>
        /// 获取或设置 SKU 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("skus")]
        [System.Text.Json.Serialization.JsonPropertyName("skus")]
        public List<Types.SKU>? SKUList { get; set; }

        /// <summary>
        /// 获取或设置发货方式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("deliver_method")]
        [System.Text.Json.Serialization.JsonPropertyName("deliver_method")]
        public int? DeliverMethod { get; set; }

        /// <summary>
        /// 获取或设置运费信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("express_info")]
        [System.Text.Json.Serialization.JsonPropertyName("express_info")]
        public Types.Express? Express { get; set; }

        /// <summary>
        /// 获取或设置额外的服务信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("extra_service")]
        [System.Text.Json.Serialization.JsonPropertyName("extra_service")]
        public Types.ExtraService? ExtraService { get; set; }

        /// <summary>
        /// 获取或设置售后信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("after_sale_info")]
        [System.Text.Json.Serialization.JsonPropertyName("after_sale_info")]
        public Types.Aftersale? Aftersale { get; set; }

        /// <summary>
        /// 获取或设置是否限制最低售卖价。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("lowest_retail_price_limit")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("lowest_retail_price_limit")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
        public bool? IsLowestRetailPriceLimited { get; set; }
    }
}
