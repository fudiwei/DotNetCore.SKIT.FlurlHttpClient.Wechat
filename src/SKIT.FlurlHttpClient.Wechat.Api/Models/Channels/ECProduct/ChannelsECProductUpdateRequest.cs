namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/product/update 接口的请求。</para>
    /// </summary>
    public class ChannelsECProductUpdateRequest : WechatApiRequest, IInferable<ChannelsECProductUpdateRequest, ChannelsECProductUpdateResponse>
    {
        public static class Types
        {
            public class HeadVideo : ChannelsECProductAddRequest.Types.HeadVideo
            {
            }

            public class Detail : ChannelsECProductAddRequest.Types.Detail
            {
            }

            public class Category : ChannelsECProductAddRequest.Types.Category
            {
            }

            public class Attribute : ChannelsECProductAddRequest.Types.__zz__Attribute
            {
                public static class Types
                {
                    public class ValueDetail : ChannelsECProductAddRequest.Types.Attribute.Types.ValueDetail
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

            public class SKU : ChannelsECProductAddRequest.Types.__zz__SKU
            {
                /// <summary>
                /// 获取或设置 SKU ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_id")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                public long? SKUId { get; set; }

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

            public class Express : ChannelsECProductAddRequest.Types.Express
            {
            }

            public class SPUDeliverInfo : ChannelsECProductAddRequest.Types.__zz__SPUDeliverInfo
            {
                /// <summary>
                /// 获取或设置商品预售信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sku_deliver_info")]
                [System.Text.Json.Serialization.JsonPropertyName("sku_deliver_info")]
                public SKUDeliverInfo? SKUDeliverInfo { get; set; }
            }

            public class SKUDeliverInfo : ChannelsECProductAddRequest.Types.SKUDeliverInfo
            {
            }

            public class Limitation : ChannelsECProductAddRequest.Types.Limitation
            {
            }

            public class ExtraService : ChannelsECProductAddRequest.Types.ExtraService
            {
            }

            public class Aftersale : ChannelsECProductAddRequest.Types.Aftersale
            {
            }

            public class Qualification : ChannelsECProductAddRequest.Types.Qualification
            {
            }

            public class SizeChart : ChannelsECProductAddRequest.Types.__zz__SizeChart
            {
                public static class Types
                {
                    public class Specification : ChannelsECProductAddRequest.Types.SizeChart.Types.__zz__Specification
                    {
                        public static class Types
                        {
                            public class SpecificationValue : ChannelsECProductAddRequest.Types.SizeChart.Types.Specification.Types.SpecificationValue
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

            public class TimingOnSale : ChannelsECProductAddRequest.Types.TimingOnSale
            {
            }

            public class FaceActivation : ChannelsECProductAddRequest.Types.FaceActivation
            {
            }

            public class QualityExpress : ChannelsECProductAddRequest.Types.QualityExpress
            {
            }

            public class ChannelInfo : ChannelsECProductAddRequest.Types.ChannelInfo
            {
            }

            public class SupplySource : ChannelsECProductAddRequest.Types.SupplySource
            {
            }
        }

        /// <summary>
        /// 获取或设置商品 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("product_id")]
        [System.Text.Json.Serialization.JsonPropertyName("product_id")]
        public long ProductId { get; set; }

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
        /// 获取或设置更新后是否立即上架。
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
        /// 获取或设置售后地址。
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
