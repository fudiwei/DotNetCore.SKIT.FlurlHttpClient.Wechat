namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/supplier/product/get 接口的响应。</para>
    /// </summary>
    public class ChannelsECSupplierProductGetResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Product
            {
                public static class Types
                {
                    public class HeadVideo : ChannelsECSupplierProductAddRequest.Types.HeadVideo
                    {
                    }

                    public class Detail : ChannelsECSupplierProductAddRequest.Types.Detail
                    {
                    }

                    public class Category : ChannelsECSupplierProductAddRequest.Types.Category
                    {
                    }

                    public class Attribute : ChannelsECSupplierProductAddRequest.Types.__zz__Attribute
                    {
                        public static class Types
                        {
                            public class ValueDetail : ChannelsECSupplierProductAddRequest.Types.Attribute.Types.ValueDetail
                            {
                            }
                        }

                        /// <summary>
                        /// 获取或设置组合输入明细列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("value_detail_list")]
                        [System.Text.Json.Serialization.JsonPropertyName("value_detail_list")]
                        public List<Types.ValueDetail>? ValueDetailList { get; set; }
                    }

                    public class Qualification : ChannelsECSupplierProductAddRequest.Types.Qualification
                    {
                    }

                    public class SKU : ChannelsECSupplierProductAddRequest.Types.__zz__SKU
                    {
                        public static class Types
                        {
                            public class PriceInfo : ChannelsECSupplierProductAddRequest.Types.SKU.Types.PriceInfo
                            {
                            }
                        }

                        /// <summary>
                        /// 获取或设置 SKU ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("sku_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long SKUId { get; set; }

                        /// <summary>
                        /// 获取或设置价格信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("price_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("price_info")]
                        public Types.PriceInfo? PriceInfo { get; set; }

                        /// <summary>
                        /// 获取或设置规格属性列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("sku_attrs")]
                        [System.Text.Json.Serialization.JsonPropertyName("sku_attrs")]
                        public List<Attribute>? AttributeList { get; set; }

                        /// <summary>
                        /// 获取或设置 SKU 状态。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("status")]
                        [System.Text.Json.Serialization.JsonPropertyName("status")]
                        public int Status { get; set; }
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

                    public class SizeChart : ChannelsECSupplierProductAddRequest.Types.__zz__SizeChart
                    {
                        public static class Types
                        {
                            public class Specification : ChannelsECSupplierProductAddRequest.Types.SizeChart.Types.__zz__Specification
                            {
                                public static class Types
                                {
                                    public class SpecificationValue : ChannelsECSupplierProductAddRequest.Types.SizeChart.Types.Specification.Types.SpecificationValue
                                    {
                                    }
                                }

                                /// <summary>
                                /// 获取或设置属性值映射列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("value_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("value_list")]
                                public List<Types.SpecificationValue>? ValueList { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置尺码规格列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("specification_list")]
                        [System.Text.Json.Serialization.JsonPropertyName("specification_list")]
                        public List<Types.Specification>? SpecificationList { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置货品 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_id")]
                [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                public long ProductId { get; set; }

                /// <summary>
                /// 获取或设置商家自定义货品 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("out_product_id")]
                [System.Text.Json.Serialization.JsonPropertyName("out_product_id")]
                public string? OutProductId { get; set; }

                /// <summary>
                /// 获取或设置货品标题。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("title")]
                [System.Text.Json.Serialization.JsonPropertyName("title")]
                public string? Title { get; set; }

                /// <summary>
                /// 获取或设置货品短标题。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("short_title")]
                [System.Text.Json.Serialization.JsonPropertyName("short_title")]
                public string? ShortTitle { get; set; }

                /// <summary>
                /// 获取或设置售后说明。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("aftersale_desc")]
                [System.Text.Json.Serialization.JsonPropertyName("aftersale_desc")]
                public string? AftersaleDescription { get; set; }

                /// <summary>
                /// 获取或设置货品头图 URL 列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("head_imgs")]
                [System.Text.Json.Serialization.JsonPropertyName("head_imgs")]
                public List<string>? HeadImageUrlList { get; set; }

                /// <summary>
                /// 获取或设置货品头图视频列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("head_videos")]
                [System.Text.Json.Serialization.JsonPropertyName("head_videos")]
                public List<Types.HeadVideo>? HeadVideoList { get; set; }

                /// <summary>
                /// 获取或设置货品详情信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("desc_info")]
                [System.Text.Json.Serialization.JsonPropertyName("desc_info")]
                public Types.Detail? Detail { get; set; }

                /// <summary>
                /// 获取或设置发货方式。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("deliver_method")]
                [System.Text.Json.Serialization.JsonPropertyName("deliver_method")]
                public int DeliverMethod { get; set; }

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
                /// 获取或设置货品状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置草稿状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("edit_status")]
                [System.Text.Json.Serialization.JsonPropertyName("edit_status")]
                public int EditStatus { get; set; }

                /// <summary>
                /// 获取或设置类目列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("cats")]
                [System.Text.Json.Serialization.JsonPropertyName("cats")]
                public List<Types.Category>? CategoryList { get; set; }

                /// <summary>
                /// 获取或设置参数属性列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("attrs")]
                [System.Text.Json.Serialization.JsonPropertyName("attrs")]
                public List<Types.Attribute>? AttributeList { get; set; }

                /// <summary>
                /// 获取或设置货品编码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("spu_code")]
                [System.Text.Json.Serialization.JsonPropertyName("spu_code")]
                public string? SPUCode { get; set; }

                /// <summary>
                /// 获取或设置品牌 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("brand_id")]
                [System.Text.Json.Serialization.JsonPropertyName("brand_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                public long? BrandId { get; set; }

                /// <summary>
                /// 获取或设置货品资质列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_qua_infos")]
                [System.Text.Json.Serialization.JsonPropertyName("product_qua_infos")]
                public List<Types.Qualification>? ProductQualificationList { get; set; }

                /// <summary>
                /// 获取或设置 SKU 列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("skus")]
                [System.Text.Json.Serialization.JsonPropertyName("skus")]
                public List<Types.SKU>? SKUList { get; set; }

                /// <summary>
                /// 获取或设置售后信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("after_sale_info")]
                [System.Text.Json.Serialization.JsonPropertyName("after_sale_info")]
                public Types.Aftersale? Aftersale { get; set; }

                /// <summary>
                /// 获取或设置尺码表信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("size_chart")]
                [System.Text.Json.Serialization.JsonPropertyName("size_chart")]
                public Types.SizeChart? SizeChart { get; set; }

                /// <summary>
                /// 获取或设置编辑时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("edit_time")]
                [System.Text.Json.Serialization.JsonPropertyName("edit_time")]
                public long? EditTimestamp { get; set; }

                /// <summary>
                /// 获取或设置销量。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("total_sold_num")]
                [System.Text.Json.Serialization.JsonPropertyName("total_sold_num")]
                public int TotalSoldCount { get; set; }

                /// <summary>
                /// 获取或设置是否限制最低售卖价。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("lowest_retail_price_limit")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("lowest_retail_price_limit")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsLowestRetailPriceLimited { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置线上数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("product")]
        [System.Text.Json.Serialization.JsonPropertyName("product")]
        public Types.Product? Product { get; set; }

        /// <summary>
        /// 获取或设置草稿数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("edit_product")]
        [System.Text.Json.Serialization.JsonPropertyName("edit_product")]
        public Types.Product? EditProduct { get; set; }
    }
}
