namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/product/add 接口的请求。</para>
    /// </summary>
    public class ChannelsECProductAddRequest : WechatApiRequest, IInferable<ChannelsECProductAddRequest, ChannelsECProductAddResponse>
    {
        public static class Types
        {
            public class HeadVideo
            {
                /// <summary>
                /// 获取或设置商品视频 URL。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("video_url")]
                [System.Text.Json.Serialization.JsonPropertyName("video_url")]
                public string? VideoUrl { get; set; }
            }

            public class Detail
            {
                /// <summary>
                /// 获取或设置商品详情图片 URL 列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("imgs")]
                [System.Text.Json.Serialization.JsonPropertyName("imgs")]
                public List<string>? ImageUrlList { get; set; }

                /// <summary>
                /// 获取或设置商品详情文字。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("desc")]
                [System.Text.Json.Serialization.JsonPropertyName("desc")]
                public string? Description { get; set; }
            }

            public class Category
            {
                /// <summary>
                /// 获取或设置商品类目 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("cat_id")]
                [System.Text.Json.Serialization.JsonPropertyName("cat_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                public long CategoryId { get; set; }
            }

            public abstract class __zz__Attribute
            {
                /// <summary>
                /// 获取或设置属性 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("attr_id")]
                [System.Text.Json.Serialization.JsonPropertyName("attr_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                public long? Id { get; set; }

                /// <summary>
                /// 获取或设置属性键。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("attr_key")]
                [System.Text.Json.Serialization.JsonPropertyName("attr_key")]
                public string? Key { get; set; }

                /// <summary>
                /// 获取或设置属性值。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("attr_value")]
                [System.Text.Json.Serialization.JsonPropertyName("attr_value")]
                public string? Value { get; set; }

                /// <summary>
                /// 获取或设置属性值 ID 列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("attr_value_id_list")]
                [System.Text.Json.Serialization.JsonPropertyName("attr_value_id_list")]
                public List<long>? ValueIdList { get; set; }

                /// <summary>
                /// 获取或设置输入形式。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("input_form")]
                [System.Text.Json.Serialization.JsonPropertyName("input_form")]
                public int? InputFormat { get; set; }
            }

            public class Attribute : __zz__Attribute
            {
                public static class Types
                {
                    public class ValueDetail
                    {
                        /// <summary>
                        /// 获取或设置属性值 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("attr_value_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("attr_value_id")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long ValueId { get; set; }

                        /// <summary>
                        /// 获取或设置属性值名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("attr_value_name")]
                        [System.Text.Json.Serialization.JsonPropertyName("attr_value_name")]
                        public string? ValueName { get; set; }

                        /// <summary>
                        /// 获取或设置占比文本。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("percent")]
                        [System.Text.Json.Serialization.JsonPropertyName("percent")]
                        public string? PercentString { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置组合输入明细列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("value_detail_list")]
                [System.Text.Json.Serialization.JsonPropertyName("value_detail_list")]
                public List<Types.ValueDetail>? ValueDetailList { get; set; }
            }

            public abstract class __zz__SKU
            {
                /// <summary>
                /// 获取或设置商家自定义 SKU ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("out_sku_id")]
                [System.Text.Json.Serialization.JsonPropertyName("out_sku_id")]
                public string? OutSKUId { get; set; }

                /// <summary>
                /// 获取或设置缩略图 Url。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("thumb_img")]
                [System.Text.Json.Serialization.JsonPropertyName("thumb_img")]
                public string? ThumbnailUrl { get; set; }

                /// <summary>
                /// 获取或设置售价（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sale_price")]
                [System.Text.Json.Serialization.JsonPropertyName("sale_price")]
                public int? SalePrice { get; set; }

                /// <summary>
                /// 获取或设置市场价（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("market_price")]
                [System.Text.Json.Serialization.JsonPropertyName("market_price")]
                public int? MarketPrice { get; set; }

                /// <summary>
                /// 获取或设置库存。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("stock_num")]
                [System.Text.Json.Serialization.JsonPropertyName("stock_num")]
                public int? Stock { get; set; }

                /// <summary>
                /// 获取或设置商品编码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_code")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_code")]
                public string? SKUCode { get; set; }

                /// <summary>
                /// 获取或设置商品条形码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("bar_code")]
                [System.Text.Json.Serialization.JsonPropertyName("bar_code")]
                public string? BarCode { get; set; }
            }

            public class SKU : __zz__SKU
            {
                /// <summary>
                /// 获取或设置商品属性列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_attrs")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_attrs")]
                public List<Attribute>? AttributeList { get; set; }

                /// <summary>
                /// 获取或设置商品配送信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_deliver_info")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_deliver_info")]
                public SKUDeliverInfo? SKUDeliverInfo { get; set; }
            }

            public class Express
            {
                /// <summary>
                /// 获取或设置运费模板 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("template_id")]
                [System.Text.Json.Serialization.JsonPropertyName("template_id")]
                public long? TemplateId { get; set; }

                /// <summary>
                /// 获取或设置商品重量（单位：克）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("weight")]
                [System.Text.Json.Serialization.JsonPropertyName("weight")]
                public int? Weight { get; set; }

                /// <summary>
                /// 获取或设置物流履约方式。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("express_type")]
                [System.Text.Json.Serialization.JsonPropertyName("express_type")]
                public int? ExpressType { get; set; }
            }

            public abstract class __zz__SPUDeliverInfo
            {
                /// <summary>
                /// 获取或设置是否生效。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_spu_range")]
                [System.Text.Json.Serialization.JsonPropertyName("is_spu_range")]
                public bool? IsSPURange { get; set; }
            }

            public class SPUDeliverInfo : __zz__SPUDeliverInfo
            {
                /// <summary>
                /// 获取或设置商品预售信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_deliver_info")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_deliver_info")]
                public SKUDeliverInfo? SKUDeliverInfo { get; set; }
            }

            public class SKUDeliverInfo
            {
                /// <summary>
                /// 获取或设置 SKU 库存情况。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("stock_type")]
                [System.Text.Json.Serialization.JsonPropertyName("stock_type")]
                public int? StockType { get; set; }

                /// <summary>
                /// 获取或设置 SKU 预售周期开始时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("presale_begin_time")]
                [System.Text.Json.Serialization.JsonPropertyName("presale_begin_time")]
                public long? PresaleBeginTimestamp { get; set; }

                /// <summary>
                /// 获取或设置 SKU 预售周期结束时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("presale_end_time")]
                [System.Text.Json.Serialization.JsonPropertyName("presale_end_time")]
                public long? PresaleEndTimestamp { get; set; }

                /// <summary>
                /// 获取或设置 SKU 发货节点。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("full_payment_presale_delivery_type")]
                [System.Text.Json.Serialization.JsonPropertyName("full_payment_presale_delivery_type")]
                public int? FullPaymentPresaleDeliveryType { get; set; }

                /// <summary>
                /// 获取或设置 SKU 发货时效。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("full_payment_presale_delivery_time")]
                [System.Text.Json.Serialization.JsonPropertyName("full_payment_presale_delivery_time")]
                public int? FullPaymentPresaleDeliveryTime { get; set; }

                /// <summary>
                /// 获取或设置是否在预售结束后自动转为现货。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("spot_after_presale_end")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("spot_after_presale_end")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool? IsSpotAfterPresaleEnd { get; set; }
            }

            public class Limitation
            {
                /// <summary>
                /// 获取或设置限购周期类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("period_type")]
                [System.Text.Json.Serialization.JsonPropertyName("period_type")]
                public int? PeriodType { get; set; }

                /// <summary>
                /// 获取或设置限购数量。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("limited_buy_num")]
                [System.Text.Json.Serialization.JsonPropertyName("limited_buy_num")]
                public int? LimitedBuyCount { get; set; }
            }

            public class ExtraService
            {
                /// <summary>
                /// 获取或设置是否支持七天无理由退货。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("seven_day_return")]
                [System.Text.Json.Serialization.JsonPropertyName("seven_day_return")]
                public int? SevenDayReturn { get; set; }

                /// <summary>
                /// 获取或设置先用后付类型。
                /// </summary>
                [Obsolete("相关接口或字段于 2024-08-05 下线。")]
                [Newtonsoft.Json.JsonProperty("pay_after_use")]
                [System.Text.Json.Serialization.JsonPropertyName("pay_after_use")]
                public int? PayAfterUse { get; set; }

                /// <summary>
                /// 获取或设置是否支持运费险。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("freight_insurance")]
                [System.Text.Json.Serialization.JsonPropertyName("freight_insurance")]
                public int? FreightInsurance { get; set; }

                /// <summary>
                /// 获取或设置是否支持假一赔三。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("fake_one_pay_three")]
                [System.Text.Json.Serialization.JsonPropertyName("fake_one_pay_three")]
                public int? FakeOnePayThree { get; set; }

                /// <summary>
                /// 获取或设置是否支持坏损包退。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("damage_guarantee")]
                [System.Text.Json.Serialization.JsonPropertyName("damage_guarantee")]
                public int? DamageGuarantee { get; set; }

                /// <summary>
                /// 获取或设置是否支持换货。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("exchange_support")]
                [System.Text.Json.Serialization.JsonPropertyName("exchange_support")]
                public int? ExchangeSupport { get; set; }

                /// <summary>
                /// 获取或设置是否支持放心买。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("buy_with_confidence")]
                [System.Text.Json.Serialization.JsonPropertyName("buy_with_confidence")]
                public int? BuyWithConfidence { get; set; }

                /// <summary>
                /// 获取或设置是否支持先检后发。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("deliver_after_check")]
                [System.Text.Json.Serialization.JsonPropertyName("deliver_after_check")]
                public int? DeliverAfterCheck { get; set; }

                /// <summary>
                /// 获取或设置是否支持上门安装。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("onsite_installation")]
                [System.Text.Json.Serialization.JsonPropertyName("onsite_installation")]
                public int? OnsiteInstallation { get; set; }
            }

            public class Aftersale
            {
                /// <summary>
                /// 获取或设置地址 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("after_sale_address_id")]
                [System.Text.Json.Serialization.JsonPropertyName("after_sale_address_id")]
                public long? AftersaleAddressId { get; set; }
            }

            public class Qualification
            {
                /// <summary>
                /// 获取或设置资质 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("qua_id")]
                [System.Text.Json.Serialization.JsonPropertyName("qua_id")]
                public long QualificationId { get; set; }

                /// <summary>
                /// 获取或设置图片 URL 列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("qua_url")]
                [System.Text.Json.Serialization.JsonPropertyName("qua_url")]
                public List<string>? PictureUrlList { get; set; }
            }

            public abstract class __zz__SizeChart
            {
                /// <summary>
                /// 获取或设置是否启用。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("enable")]
                [System.Text.Json.Serialization.JsonPropertyName("enable")]
                public bool IsEnabled { get; set; }
            }

            public class SizeChart : __zz__SizeChart
            {
                public static class Types
                {
                    public abstract class __zz__Specification
                    {
                        /// <summary>
                        /// 获取或设置名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("name")]
                        [System.Text.Json.Serialization.JsonPropertyName("name")]
                        public string? Name { get; set; }

                        /// <summary>
                        /// 获取或设置单位。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("unit")]
                        [System.Text.Json.Serialization.JsonPropertyName("unit")]
                        public string? Unit { get; set; }

                        /// <summary>
                        /// 获取或设置属性值是否为区间。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("is_range")]
                        [System.Text.Json.Serialization.JsonPropertyName("is_range")]
                        public bool IsRange { get; set; }
                    }

                    public class Specification : __zz__Specification
                    {
                        public static class Types
                        {
                            public class SpecificationValue
                            {
                                /// <summary>
                                /// 获取或设置尺码值。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("key")]
                                [System.Text.Json.Serialization.JsonPropertyName("key")]
                                public string? Key { get; set; }

                                /// <summary>
                                /// 获取或设置属性值。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("value")]
                                [System.Text.Json.Serialization.JsonPropertyName("value")]
                                public string? Value { get; set; }

                                /// <summary>
                                /// 获取或设置属性值的左边界。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("left")]
                                [System.Text.Json.Serialization.JsonPropertyName("left")]
                                public string? Left { get; set; }

                                /// <summary>
                                /// 获取或设置属性值的右边界。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("right")]
                                [System.Text.Json.Serialization.JsonPropertyName("right")]
                                public string? Right { get; set; }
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

            public class TimingOnSale
            {
                /// <summary>
                /// 获取或设置状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置开售时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("onsale_time")]
                [System.Text.Json.Serialization.JsonPropertyName("onsale_time")]
                public long? OnSaleTimestamp { get; set; }

                /// <summary>
                /// 获取或设置是否隐藏价格。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_hide_price")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("is_hide_price")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool? IsHidePrice { get; set; }
            }

            public class FaceActivation
            {
                /// <summary>
                /// 获取或设置是否开通。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_open")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("is_open")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsOpen { get; set; }

                /// <summary>
                /// 获取或设置信息采集标准。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("collect_standard_id")]
                [System.Text.Json.Serialization.JsonPropertyName("collect_standard_id")]
                public int? CollectStandardId { get; set; }
            }

            public class QualityExpress
            {
                /// <summary>
                /// 获取或设置承诺运力列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("promised_carrier_list")]
                [System.Text.Json.Serialization.JsonPropertyName("promised_carrier_list")]
                public List<int>? PromisedCarrierList { get; set; }
            }

            public class ChannelInfo
            {
                /// <summary>
                /// 获取或设置商品渠道角色。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("channel_role")]
                [System.Text.Json.Serialization.JsonPropertyName("channel_role")]
                public int? ChannelRole { get; set; }

                /// <summary>
                /// 获取或设置主品商品 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("master_product_id")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.StringifiedNumberConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("master_product_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString | System.Text.Json.Serialization.JsonNumberHandling.WriteAsString)]
                public long? MasterProductId { get; set; }
            }

            public class SupplySource
            {
                /// <summary>
                /// 获取或设置供货来源类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supply_source")]
                [System.Text.Json.Serialization.JsonPropertyName("supply_source")]
                public int SupplySourceType { get; set; }

                /// <summary>
                /// 获取或设置第三方货源 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("third_party_source_id")]
                [System.Text.Json.Serialization.JsonPropertyName("third_party_source_id")]
                public long? ThirdPartySourceId { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置商家自定义商品 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_product_id")]
        [System.Text.Json.Serialization.JsonPropertyName("out_product_id")]
        public string? OutProductId { get; set; }

        /// <summary>
        /// 获取或设置商品标题。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("title")]
        [System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// 获取或设置商品短标题。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("short_title")]
        [System.Text.Json.Serialization.JsonPropertyName("short_title")]
        public string? ShortTitle { get; set; }

        /// <summary>
        /// 获取或设置商品头图 URL 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("head_imgs")]
        [System.Text.Json.Serialization.JsonPropertyName("head_imgs")]
        public List<string>? HeadImageUrlList { get; set; }

        /// <summary>
        /// 获取或设置商品头图视频列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("head_videos")]
        [System.Text.Json.Serialization.JsonPropertyName("head_videos")]
        public List<Types.HeadVideo>? HeadVideoList { get; set; }

        /// <summary>
        /// 获取或设置商品详情信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("desc_info")]
        [System.Text.Json.Serialization.JsonPropertyName("desc_info")]
        public Types.Detail? Detail { get; set; }

        /// <summary>
        /// 获取或设置商品头图 3:4 主图 URL 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("vertical_head_imgs")]
        [System.Text.Json.Serialization.JsonPropertyName("vertical_head_imgs")]
        public List<string>? VerticalHeadImageUrlList { get; set; }

        /// <summary>
        /// 获取或设置商品头图白底图 URL 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("white_bg_imgs")]
        [System.Text.Json.Serialization.JsonPropertyName("white_bg_imgs")]
        public List<string>? WhiteBackgroundImageUrlList { get; set; }

        /// <summary>
        /// 获取或设置商品类目列表。
        /// </summary>
        [Obsolete("相关接口或字段于 2024-10-28 下线。")]
        [Newtonsoft.Json.JsonProperty("cats")]
        [System.Text.Json.Serialization.JsonPropertyName("cats")]
        public List<Types.Category>? CategoryList { get; set; }

        /// <summary>
        /// 获取或设置新版商品类目列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("cats_v2")]
        [System.Text.Json.Serialization.JsonPropertyName("cats_v2")]
        public List<Types.Category>? CategoryV2List { get; set; }

        /// <summary>
        /// 获取或设置商品属性列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("attrs")]
        [System.Text.Json.Serialization.JsonPropertyName("attrs")]
        public List<Types.Attribute>? AttributeList { get; set; }

        /// <summary>
        /// 获取或设置商品编码。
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
        /// 获取或设置商品资质图片媒体文件标识 ID 列表。
        /// </summary>
        [Obsolete("相关接口或字段于 2024-04-29 下线。")]
        [Newtonsoft.Json.JsonProperty("qualifications")]
        [System.Text.Json.Serialization.JsonPropertyName("qualifications")]
        public List<string>? QualificationPictureMediaIdList { get; set; }

        /// <summary>
        /// 获取或设置商品资质列表。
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
        /// 获取或设置发货方式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("deliver_method")]
        [System.Text.Json.Serialization.JsonPropertyName("deliver_method")]
        public int? DeliverMethod { get; set; }

        /// <summary>
        /// 获取或设置发货账号类型列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("deliver_acct_type")]
        [System.Text.Json.Serialization.JsonPropertyName("deliver_acct_type")]
        public List<int>? DeliverAccountTypeList { get; set; }

        /// <summary>
        /// 获取或设置运费信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("express_info")]
        [System.Text.Json.Serialization.JsonPropertyName("express_info")]
        public Types.Express? Express { get; set; }

        /// <summary>
        /// 获取或设置限购信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limited_info")]
        [System.Text.Json.Serialization.JsonPropertyName("limited_info")]
        public Types.Limitation? Limitation { get; set; }

        /// <summary>
        /// 获取或设置额外的服务信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("extra_service")]
        [System.Text.Json.Serialization.JsonPropertyName("extra_service")]
        public Types.ExtraService? ExtraService { get; set; }

        /// <summary>
        /// 获取或设置创建后是否立即上架。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("listing")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("listing")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
        public bool? IsListing { get; set; }

        [Obsolete("请使用 `IsListing` 属性替代。", error: true)]
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public bool? RequireListing
        {
            get { return IsListing; }
            set { IsListing = value; }
        }

        /// <summary>
        /// 获取或设置是否在店铺首页隐藏。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("hide_in_window")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("hide_in_window")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
        public bool? IsHideInWindow { get; set; }

        /// <summary>
        /// 获取或设置售后信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("after_sale_info")]
        [System.Text.Json.Serialization.JsonPropertyName("after_sale_info")]
        public Types.Aftersale? Aftersale { get; set; }

        /// <summary>
        /// 获取或设置售后说明。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("aftersale_desc")]
        [System.Text.Json.Serialization.JsonPropertyName("aftersale_desc")]
        public string? AftersaleDescription { get; set; }

        /// <summary>
        /// 获取或设置尺码表信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("size_chart")]
        [System.Text.Json.Serialization.JsonPropertyName("size_chart")]
        public Types.SizeChart? SizeChart { get; set; }

        /// <summary>
        /// 获取或设置待开售信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("timing_onsale_info")]
        [System.Text.Json.Serialization.JsonPropertyName("timing_onsale_info")]
        public Types.TimingOnSale? TimingOnSale { get; set; }

        /// <summary>
        /// 获取或设置商品预售信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("spu_deliver_info")]
        [System.Text.Json.Serialization.JsonPropertyName("spu_deliver_info")]
        public Types.SPUDeliverInfo? SPUDeliverInfo { get; set; }

        /// <summary>
        /// 获取或设置当面激活服务设置信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("face_activation")]
        [System.Text.Json.Serialization.JsonPropertyName("face_activation")]
        public Types.FaceActivation? FaceActivation { get; set; }

        /// <summary>
        /// 获取或设置优质快递发货设置信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("quality_express")]
        [System.Text.Json.Serialization.JsonPropertyName("quality_express")]
        public Types.QualityExpress? QualityExpress { get; set; }

        /// <summary>
        /// 获取或设置商品渠道角色信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("channel_info")]
        [System.Text.Json.Serialization.JsonPropertyName("channel_info")]
        public Types.ChannelInfo? ChannelInfo { get; set; }

        /// <summary>
        /// 获取或设置供货货品信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("supply_source")]
        [System.Text.Json.Serialization.JsonPropertyName("supply_source")]
        public Types.SupplySource? SupplySource { get; set; }

        /// <summary>
        /// 获取或设置发布模式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("release_mode")]
        [System.Text.Json.Serialization.JsonPropertyName("release_mode")]
        public int? ReleaseMode { get; set; }
    }
}
