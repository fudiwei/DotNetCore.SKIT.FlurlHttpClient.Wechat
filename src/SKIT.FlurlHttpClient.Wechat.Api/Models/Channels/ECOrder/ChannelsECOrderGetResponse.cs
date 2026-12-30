namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/order/get 接口的响应。</para>
    /// </summary>
    public class ChannelsECOrderGetResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Order
            {
                public static class Types
                {
                    public class OrderDetail
                    {
                        public static class Types
                        {
                            public class Product
                            {
                                public static class Types
                                {
                                    public class Attribute : ChannelsECProductGetResponse.Types.Product.Types.Attribute
                                    {
                                    }

                                    public class ExtraService
                                    {
                                        /// <summary>
                                        /// 获取或设置是否支持七天无理由退货。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("seven_day_return")]
                                        [System.Text.Json.Serialization.JsonPropertyName("seven_day_return")]
                                        public int SevenDayReturn { get; set; }

                                        /// <summary>
                                        /// 获取或设置是否支持运费险。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("freight_insurance")]
                                        [System.Text.Json.Serialization.JsonPropertyName("freight_insurance")]
                                        public int FreightInsurance { get; set; }

                                        /// <summary>
                                        /// 获取或设置是否支持奢品保障。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("luxury_guarantee")]
                                        [System.Text.Json.Serialization.JsonPropertyName("luxury_guarantee")]
                                        public int LuxuryGuarantee { get; set; }
                                    }

                                    public abstract class __zz__LogisticsService
                                    {
                                        /// <summary>
                                        /// 获取或设置优质快递发货类型。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("quality_express")]
                                        [System.Text.Json.Serialization.JsonPropertyName("quality_express")]
                                        public int QualityExpress { get; set; }
                                    }

                                    public class LogisticsService : __zz__LogisticsService
                                    {
                                        public static class Types
                                        {
                                            public class FaceActivation
                                            {
                                                public static class Types
                                                {
                                                    public class Image
                                                    {
                                                        /// <summary>
                                                        /// 获取或设置图片类型。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("image_type")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("image_type")]
                                                        public int ImageType { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置图片 URL。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("image_url")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("image_url")]
                                                        public string? ImageUrl { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置创建时间戳。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("image_create_time")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("image_create_time")]
                                                        public long CreateTimestamp { get; set; }
                                                    }
                                                }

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

                                                /// <summary>
                                                /// 获取或设置发货 SN 码。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("sn_code")]
                                                [System.Text.Json.Serialization.JsonPropertyName("sn_code")]
                                                public string? SNCode { get; set; }

                                                /// <summary>
                                                /// 获取或设置发货 IMEI1 码。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("imei1")]
                                                [System.Text.Json.Serialization.JsonPropertyName("imei1")]
                                                public string? IMEI1Code { get; set; }

                                                /// <summary>
                                                /// 获取或设置发货 IMEI2 码。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("imei2")]
                                                [System.Text.Json.Serialization.JsonPropertyName("imei2")]
                                                public string? IMEI2Code { get; set; }

                                                /// <summary>
                                                /// 获取或设置激活状态。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("activation_status")]
                                                [System.Text.Json.Serialization.JsonPropertyName("activation_status")]
                                                public int? ActivationStatus { get; set; }

                                                /// <summary>
                                                /// 获取或设置核验结果。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("check_status")]
                                                [System.Text.Json.Serialization.JsonPropertyName("check_status")]
                                                public int? CheckStatus { get; set; }

                                                /// <summary>
                                                /// 获取或设置核验图片列表。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("images")]
                                                [System.Text.Json.Serialization.JsonPropertyName("images")]
                                                public List<Types.Image>? ImageList { get; set; }
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置当面激活服务设置信息。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("face_activation")]
                                        [System.Text.Json.Serialization.JsonPropertyName("face_activation")]
                                        public Types.FaceActivation? FaceActivation { get; set; }
                                    }

                                    public class SKUDeliverInfo
                                    {
                                        /// <summary>
                                        /// 获取或设置商品发货类型。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("stock_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("stock_type")]
                                        public int StockType { get; set; }

                                        /// <summary>
                                        /// 获取或设置预计发货时间戳。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("predict_delivery_time")]
                                        [System.Text.Json.Serialization.JsonPropertyName("predict_delivery_time")]
                                        public long? PredictDeliveryTimestamp { get; set; }

                                        /// <summary>
                                        /// 获取或设置预售类型。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("full_payment_presale_delivery_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("full_payment_presale_delivery_type")]
                                        public int? FullPaymentPresaleDeliveryType { get; set; }
                                    }

                                    public class OrderProductCoupon
                                    {
                                        /// <summary>
                                        /// 获取或设置优惠券类型。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("coupon_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("coupon_type")]
                                        public int CouponType { get; set; }

                                        /// <summary>
                                        /// 获取或设置用户优惠券 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("user_coupon_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("user_coupon_id")]
                                        public string? UserCouponId { get; set; }

                                        /// <summary>
                                        /// 获取或设置优惠券 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("coupon_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("coupon_id")]
                                        public string? CouponId { get; set; }

                                        /// <summary>
                                        /// 获取或设置优惠金额（单位：分）。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("discounted_price")]
                                        [System.Text.Json.Serialization.JsonPropertyName("discounted_price")]
                                        public int? DiscountedPrice { get; set; }
                                    }

                                    public class OrderProductItemList
                                    {
                                        public static class Types
                                        {
                                            public class BlindBoxInfo
                                            {
                                                /// <summary>
                                                /// 获取或设置商家盲盒系列 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("out_series_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("out_series_id")]
                                                public string? OutSerieId { get; set; }

                                                /// <summary>
                                                /// 获取或设置盲盒系列 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("blind_box_series_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("blind_box_series_id")]
                                                public string? SerieId { get; set; }

                                                /// <summary>
                                                /// 获取或设置盲盒款式 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("blind_box_item_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("blind_box_item_id")]
                                                public string? ItemId { get; set; }

                                                /// <summary>
                                                /// 获取或设置标题。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("title")]
                                                [System.Text.Json.Serialization.JsonPropertyName("title")]
                                                public string? Title { get; set; }

                                                /// <summary>
                                                /// 获取或设置图片 URL。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("img_url")]
                                                [System.Text.Json.Serialization.JsonPropertyName("img_url")]
                                                public string? ImageUrl { get; set; }

                                                /// <summary>
                                                /// 获取或设置拆盒时间戳。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("unwrap_time")]
                                                [System.Text.Json.Serialization.JsonPropertyName("unwrap_time")]
                                                public long? UnwrapTimestamp { get; set; }
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置商品编号。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("item_unique_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("item_unique_id")]
                                        public string? ItemUniqueId { get; set; }

                                        /// <summary>
                                        /// 获取或设置盲盒信息。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("blind_box_info")]
                                        [System.Text.Json.Serialization.JsonPropertyName("blind_box_info")]
                                        public Types.BlindBoxInfo? BlindBoxInfo { get; set; }
                                    }

                                    public class Voucher
                                    {
                                        /// <summary>
                                        /// 获取或设置团购优惠券码。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("voucher_code")]
                                        [System.Text.Json.Serialization.JsonPropertyName("voucher_code")]
                                        public string? VoucherCode { get; set; }

                                        /// <summary>
                                        /// 获取或设置团购优惠券类型。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("voucher_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("voucher_type")]
                                        public int VoucherType { get; set; }

                                        /// <summary>
                                        /// 获取或设置团购优惠券价格（单位：分）。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("voucher_buy_amount")]
                                        [System.Text.Json.Serialization.JsonPropertyName("voucher_buy_amount")]
                                        public int VoucherBuyAmount { get; set; }

                                        /// <summary>
                                        /// 获取或设置次卡序号标识。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("time_index")]
                                        [System.Text.Json.Serialization.JsonPropertyName("time_index")]
                                        public int? TimeIndex { get; set; }
                                    }

                                    public class VoucherProduct
                                    {
                                        /// <summary>
                                        /// 获取或设置是否需要预约。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("need_appointment")]
                                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                                        [System.Text.Json.Serialization.JsonPropertyName("need_appointment")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                                        public bool? RequireAppointment { get; set; }
                                    }

                                    public class ChangeSKUInfo
                                    {
                                        /// <summary>
                                        /// 获取或设置发货前更换 SKU 状态。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("preshipment_change_sku_state")]
                                        [System.Text.Json.Serialization.JsonPropertyName("preshipment_change_sku_state")]
                                        public int PreshipmentChangeSKUState { get; set; }

                                        /// <summary>
                                        /// 获取或设置原 SKU ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("old_sku_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("old_sku_id")]
                                        public long OldSKUId { get; set; }

                                        /// <summary>
                                        /// 获取或设置新 SKU ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("new_sku_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("new_sku_id")]
                                        public long NewSKUId { get; set; }

                                        /// <summary>
                                        /// 获取或设置商家处理请求的最后时间戳。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("ddl_time_stamp")]
                                        [System.Text.Json.Serialization.JsonPropertyName("ddl_time_stamp")]
                                        public long? DeadlineTimestamp { get; set; }
                                    }

                                    public class AcceptChangeSKUInfo
                                    {
                                        /// <summary>
                                        /// 获取或设置是否更换 SKU。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("change_sku")]
                                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                                        [System.Text.Json.Serialization.JsonPropertyName("change_sku")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                                        public bool ChangeSKU { get; set; }

                                        /// <summary>
                                        /// 获取或设置原 SKU ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("old_sku_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("old_sku_id")]
                                        public long OldSKUId { get; set; }

                                        /// <summary>
                                        /// 获取或设置是否收礼者拉起过“选一款”半屏。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("receiver_choose_sku")]
                                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                                        [System.Text.Json.Serialization.JsonPropertyName("receiver_choose_sku")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                                        public bool? IsReceiverChooseSKU { get; set; }
                                    }

                                    public class FreeGiftInfo
                                    {
                                        public static class Types
                                        {
                                            public class MainProduct
                                            {
                                                /// <summary>
                                                /// 获取或设置商品 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("product_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                                public long ProductId { get; set; }

                                                /// <summary>
                                                /// 获取或设置 SKU ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                                public long SKUId { get; set; }

                                                /// <summary>
                                                /// 获取或设置活动 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("task_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("task_id")]
                                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                                public long TaskId { get; set; }

                                                /// <summary>
                                                /// 获取或设置赠品数量。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("gift_cnt")]
                                                [System.Text.Json.Serialization.JsonPropertyName("gift_cnt")]
                                                public int Count { get; set; }
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置赠品对应的主商品列表。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("main_product_list")]
                                        [System.Text.Json.Serialization.JsonPropertyName("main_product_list")]
                                        public List<Types.MainProduct>? MainProductList { get; set; }
                                    }

                                    public class Dropship
                                    {
                                        /// <summary>
                                        /// 获取或设置代发单 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("ds_order_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("ds_order_id")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                        public string? DropshipOrderId { get; set; }
                                    }

                                    public class SupplyOrder
                                    {
                                        /// <summary>
                                        /// 获取或设置供货单 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("supply_order_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("supply_order_id")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                        public string? SupplyOrderId { get; set; }
                                    }

                                    public class CustomInfo : OrderDetail.Types.CustomInfo
                                    {
                                    }
                                }

                                /// <summary>
                                /// 获取或设置商品 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("product_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long ProductId { get; set; }

                                /// <summary>
                                /// 获取或设置 SKU ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long SKUId { get; set; }

                                /// <summary>
                                /// 获取或设置商品数量。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_cnt")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_cnt")]
                                public int Count { get; set; }

                                /// <summary>
                                /// 获取或设置商品编码。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_code")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_code")]
                                public string? SKUCode { get; set; }

                                /// <summary>
                                /// 获取或设置正在售后流程中的商品数量。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("on_aftersale_sku_cnt")]
                                [System.Text.Json.Serialization.JsonPropertyName("on_aftersale_sku_cnt")]
                                public int OnAftersaleCount { get; set; }

                                /// <summary>
                                /// 获取或设置已完成售后流程的商品数量。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("finish_aftersale_sku_cnt")]
                                [System.Text.Json.Serialization.JsonPropertyName("finish_aftersale_sku_cnt")]
                                public int FinishAftersaleCount { get; set; }

                                /// <summary>
                                /// 获取或设置商品标题。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("title")]
                                [System.Text.Json.Serialization.JsonPropertyName("title")]
                                public string? Title { get; set; }

                                /// <summary>
                                /// 获取或设置商品缩略图 URL。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("thumb_img")]
                                [System.Text.Json.Serialization.JsonPropertyName("thumb_img")]
                                public string? ThumbnailUrl { get; set; }

                                /// <summary>
                                /// 获取或设置商品常量编号。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("product_unique_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("product_unique_id")]
                                public string? ProductUniqueId { get; set; }

                                /// <summary>
                                /// 获取或设置商品原价（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("market_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("market_price")]
                                public int MarketPrice { get; set; }

                                /// <summary>
                                /// 获取或设置商品售价（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sale_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("sale_price")]
                                public int SalePrice { get; set; }

                                /// <summary>
                                /// 获取或设置商品实付价（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("real_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("real_price")]
                                public int? RealPrice { get; set; }

                                /// <summary>
                                /// 获取或设置优惠后 SKU 总价（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("estimate_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("estimate_price")]
                                public int? EstimatePrice { get; set; }

                                /// <summary>
                                /// 获取或设置商家优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("merchant_discounted_price")]
                                public int? MerchantDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置达人优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("finder_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("finder_discounted_price")]
                                public int? FinderDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置一起买优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("bulkbuy_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("bulkbuy_discounted_price")]
                                public int? BulkBuyDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置平台券优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("cash_coupon_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("cash_coupon_discounted_price")]
                                public int? CashCouponDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置限时抢购优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("limited_discount_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("limited_discount_discounted_price")]
                                public int? LimitedDiscountDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置活动商家补贴金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("platform_activity_merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("platform_activity_merchant_discounted_price")]
                                public int? PlatformActivityMerchantDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置国补优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("national_subsidy_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("national_subsidy_discounted_price")]
                                public int? NationalSubsidyDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置国补优惠商家出资金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("national_subsidy_merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("national_subsidy_merchant_discounted_price")]
                                public int? NationalSubsidyMerchantDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置是否修改过价格。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_change_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("is_change_price")]
                                public bool? IsPriceChanged { get; set; }

                                /// <summary>
                                /// 获取或设置改价后 SKU 总价（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("change_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("change_price")]
                                public int? ChangePrice { get; set; }

                                /// <summary>
                                /// 获取或设置是否使用了会员积分抵扣。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("use_deduction")]
                                [System.Text.Json.Serialization.JsonPropertyName("use_deduction")]
                                public bool? IsUseDeduction { get; set; }

                                /// <summary>
                                /// 获取或设置会员积分抵扣金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("deduction_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("deduction_price")]
                                public int? DeductionPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内商品维度会员权益优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("vip_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("vip_discounted_price")]
                                public int? VipDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内商品维度小店金币抵扣优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("point_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("point_discounted_price")]
                                public int? PointDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置商家点赞买优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("normal_friends_like_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("normal_friends_like_discounted_price")]
                                public int? NormalFriendsLikeDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内商品维度商家实收金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_merchant_receive_amount")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_merchant_receive_amount")]
                                public int? SKUMerchantReceiveAmount { get; set; }

                                /// <summary>
                                /// 获取或设置商家自定义商品 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("out_product_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("out_product_id")]
                                public string? OutProductId { get; set; }

                                /// <summary>
                                /// 获取或设置商家自定义 SKU ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("out_sku_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("out_sku_id")]
                                public string? OutSKUId { get; set; }

                                /// <summary>
                                /// 获取或设置外部仓库 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("out_warehouse_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("out_warehouse_id")]
                                public string? OutWarehouseId { get; set; }

                                /// <summary>
                                /// 获取或设置商品属性列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_attrs")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_attrs")]
                                public List<Types.Attribute>? AttributeList { get; set; }

                                /// <summary>
                                /// 获取或设置商品发货信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_deliver_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_deliver_info")]
                                public Types.SKUDeliverInfo? SKUDeliverInfo { get; set; }

                                /// <summary>
                                /// 获取或设置额外的服务信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("extra_service")]
                                [System.Text.Json.Serialization.JsonPropertyName("extra_service")]
                                public Types.ExtraService? ExtraService { get; set; }

                                /// <summary>
                                /// 获取或设置商品物流服务信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("logistics_service")]
                                [System.Text.Json.Serialization.JsonPropertyName("logistics_service")]
                                public Types.LogisticsService? LogisticsService { get; set; }

                                /// <summary>
                                /// 获取或设置商品发货截止日期时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("delivery_deadline")]
                                [System.Text.Json.Serialization.JsonPropertyName("delivery_deadline")]
                                public long? DeliveryDeadlineTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置商品优惠券信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("order_product_coupon_info_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("order_product_coupon_info_list")]
                                public List<Types.OrderProductCoupon>? OrderProductCouponList { get; set; }

                                /// <summary>
                                /// 获取或设置商品具体信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("order_product_item_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("order_product_item_list")]
                                public Types.OrderProductItemList? OrderProductItemList { get; set; }

                                /// <summary>
                                /// 获取或设置团购优惠列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("voucher_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("voucher_list")]
                                public List<Types.Voucher>? VoucherList { get; set; }

                                /// <summary>
                                /// 获取或设置本地生活信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("voucher_product_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("voucher_product_info")]
                                public Types.VoucherProduct? VoucherProduct { get; set; }

                                /// <summary>
                                /// 获取或设置是否为赠品。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_free_gift")]
                                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                                [System.Text.Json.Serialization.JsonPropertyName("is_free_gift")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                                public bool? IsFreeGift { get; set; }

                                /// <summary>
                                /// 获取或设置赠品信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("free_gift_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("free_gift_info")]
                                public Types.FreeGiftInfo? FreeGiftInfo { get; set; }

                                /// <summary>
                                /// 获取或设置是否为闪购商品。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_flash_sale")]
                                [System.Text.Json.Serialization.JsonPropertyName("is_flash_sale")]
                                public bool? IsFlashSale { get; set; }

                                /// <summary>
                                /// 获取或设置更换 SKU 信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("change_sku_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("change_sku_info")]
                                public Types.ChangeSKUInfo? ChangeSKUInfo { get; set; }

                                /// <summary>
                                /// 获取或设置收礼更换 SKU 信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("accept_change_sku_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("accept_change_sku_info")]
                                public Types.AcceptChangeSKUInfo? AcceptChangeSKUInfo { get; set; }

                                /// <summary>
                                /// 获取或设置代发信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("dropship_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("dropship_info")]
                                public Types.Dropship? Dropship { get; set; }

                                /// <summary>
                                /// 获取或设置代发信息列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("dropship_info_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("dropship_info_list")]
                                public List<Types.Dropship>? DropshipList { get; set; }

                                /// <summary>
                                /// 获取或设置供货单信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("supply_order_product_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("supply_order_product_info")]
                                public Types.SupplyOrder? SupplyOrder { get; set; }

                                /// <summary>
                                /// 获取或设置商品定制信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("custom_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("custom_info")]
                                public Types.CustomInfo? CustomInfo { get; set; }
                            }

                            public class PayInfo
                            {
                                public static class Types
                                {
                                    public class InstallmentPay
                                    {
                                        /// <summary>
                                        /// 获取或设置分期期数。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("selected_periods")]
                                        [System.Text.Json.Serialization.JsonPropertyName("selected_periods")]
                                        public int SelectedPeriods { get; set; }

                                        /// <summary>
                                        /// 获取或设置分期服务费率（单位：万分数）。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("fee_rate")]
                                        [System.Text.Json.Serialization.JsonPropertyName("fee_rate")]
                                        public int FeeRate { get; set; }

                                        /// <summary>
                                        /// 获取或设置分期服务费金额（单位：分）。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("subsidy_fee")]
                                        [System.Text.Json.Serialization.JsonPropertyName("subsidy_fee")]
                                        public int SubsidyFee { get; set; }

                                        /// <summary>
                                        /// 获取或设置出资方式。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("funder_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("funder_type")]
                                        public int FunderType { get; set; }
                                    }
                                }

                                /// <summary>
                                /// 获取或设置预支付单号。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("prepay_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("prepay_id")]
                                public string? PrepayId { get; set; }

                                /// <summary>
                                /// 获取或设置预支付时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("prepay_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("prepay_time")]
                                public long PrepayTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置微信支付交易单号。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("transaction_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("transaction_id")]
                                public string? TransactionId { get; set; }

                                /// <summary>
                                /// 获取或设置付款时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("pay_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("pay_time")]
                                public long? PayTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置支付方式。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("payment_method")]
                                [System.Text.Json.Serialization.JsonPropertyName("payment_method")]
                                public int? PaymentMethod { get; set; }

                                /// <summary>
                                /// 获取或设置分期付款信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("installment_pay_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("installment_pay_info")]
                                public Types.InstallmentPay? InstallmentPay { get; set; }
                            }

                            public class PriceInfo
                            {
                                /// <summary>
                                /// 获取或设置商品金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("product_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("product_price")]
                                public int ProductPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("order_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("order_price")]
                                public int OrderPrice { get; set; }

                                /// <summary>
                                /// 获取或设置运费（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("freight")]
                                [System.Text.Json.Serialization.JsonPropertyName("freight")]
                                public int FreightPrice { get; set; }

                                /// <summary>
                                /// 获取或设置优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("discounted_price")]
                                public int DiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置是否有优惠。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_discounted")]
                                [System.Text.Json.Serialization.JsonPropertyName("is_discounted")]
                                public bool IsDiscounted { get; set; }

                                /// <summary>
                                /// 获取或设置订单原始价格（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("original_order_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("original_order_price")]
                                public int? OriginalOrderPrice { get; set; }

                                /// <summary>
                                /// 获取或设置商品预估价格（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("estimate_product_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("estimate_product_price")]
                                public int? EstimatedProductPrice { get; set; }

                                /// <summary>
                                /// 获取或设置改价后降低金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("change_down_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("change_down_price")]
                                public int? ChangedDownPrice { get; set; }

                                /// <summary>
                                /// 获取或设置改价后运费（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("change_freight")]
                                [System.Text.Json.Serialization.JsonPropertyName("change_freight")]
                                public int? ChangedFreightPrice { get; set; }

                                /// <summary>
                                /// 获取或设置是否修改运费。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_change_freight")]
                                [System.Text.Json.Serialization.JsonPropertyName("is_change_freight")]
                                public bool? IsFreightChanged { get; set; }

                                /// <summary>
                                /// 获取或设置是否使用了会员积分抵扣。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("use_deduction")]
                                [System.Text.Json.Serialization.JsonPropertyName("use_deduction")]
                                public bool? IsUseDeduction { get; set; }

                                /// <summary>
                                /// 获取或设置会员积分抵扣金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("deduction_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("deduction_price")]
                                public int? DeductionPrice { get; set; }

                                /// <summary>
                                /// 获取或设置商家实收金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("merchant_receieve_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("merchant_receieve_price")]
                                public int MerchantReceievePrice { get; set; }

                                /// <summary>
                                /// 获取或设置商家优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("merchant_discounted_price")]
                                public int MerchantDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置达人优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("finder_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("finder_discounted_price")]
                                public int FinderDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内商品维度会员权益优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("vip_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("vip_discounted_price")]
                                public int? VipDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内平台券优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("cash_coupon_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("cash_coupon_discounted_price")]
                                public int? CashCouponDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置活动商家补贴金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("platform_activity_merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("platform_activity_merchant_discounted_price")]
                                public int? PlatformActivityMerchantDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内一起买优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("bulkbuy_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("bulkbuy_discounted_price")]
                                public int? BulkBuyDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内限时抢购优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("limited_discount_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("limited_discount_discounted_price")]
                                public int? LimitedDiscountDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内国补优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("national_subsidy_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("national_subsidy_discounted_price")]
                                public int? NationalSubsidyDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置订单内国补优惠商家出资金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("national_subsidy_merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("national_subsidy_merchant_discounted_price")]
                                public int? NationalSubsidyMerchantDiscountedPrice { get; set; }
                            }

                            public class Delivery
                            {
                                public static class Types
                                {
                                    public class DeliveryProduct
                                    {
                                        public static class Types
                                        {
                                            public class Product
                                            {
                                                /// <summary>
                                                /// 获取或设置商品 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("product_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                                public long ProductId { get; set; }

                                                /// <summary>
                                                /// 获取或设置 SKU ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                                public long SKUId { get; set; }

                                                /// <summary>
                                                /// 获取或设置商品数量。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("product_cnt")]
                                                [System.Text.Json.Serialization.JsonPropertyName("product_cnt")]
                                                public int Count { get; set; }
                                            }

                                            public class ExtraLogistics
                                            {
                                                public static class Types
                                                {
                                                    public class WarehouseAddress
                                                    {
                                                        /// <summary>
                                                        /// 获取或设置省份。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("province")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("province")]
                                                        public string? Province { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置城市。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("city")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("city")]
                                                        public string? City { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置区县。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("county")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("county")]
                                                        public string? District { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置街道。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("street")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("street")]
                                                        public string? Street { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置详细地址。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("address")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("address")]
                                                        public string? DetailAddress { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置联系人。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("name")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("name")]
                                                        public string? Name { get; set; }

                                                        /// <summary>
                                                        /// 获取或设置联系电话。
                                                        /// </summary>
                                                        [Newtonsoft.Json.JsonProperty("mobile")]
                                                        [System.Text.Json.Serialization.JsonPropertyName("mobile")]
                                                        public string? MobileNumber { get; set; }
                                                    }
                                                }

                                                /// <summary>
                                                /// 获取或设置快递公司 ID。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("delivery_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("delivery_id")]
                                                public string? DeliveryId { get; set; }

                                                /// <summary>
                                                /// 获取或设置快递单号。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("waybill_id")]
                                                [System.Text.Json.Serialization.JsonPropertyName("waybill_id")]
                                                public string? WaybillId { get; set; }

                                                /// <summary>
                                                /// 获取或设置中转仓地址信息。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("warehouse_address")]
                                                [System.Text.Json.Serialization.JsonPropertyName("warehouse_address")]
                                                public Types.WarehouseAddress? WarehouseAddress { get; set; }
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置快递方式。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("deliver_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("deliver_type")]
                                        public int DeliverType { get; set; }

                                        /// <summary>
                                        /// 获取或设置快递公司 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("delivery_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("delivery_id")]
                                        public string? DeliveryId { get; set; }

                                        /// <summary>
                                        /// 获取或设置快递公司名称。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("delivery_name")]
                                        [System.Text.Json.Serialization.JsonPropertyName("delivery_name")]
                                        public string? DeliveryName { get; set; }

                                        /// <summary>
                                        /// 获取或设置快递单号。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("waybill_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("waybill_id")]
                                        public string? WaybillId { get; set; }

                                        /// <summary>
                                        /// 获取或设置发货时间戳。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("delivery_time")]
                                        [System.Text.Json.Serialization.JsonPropertyName("delivery_time")]
                                        public long DeliveryTimestamp { get; set; }

                                        /// <summary>
                                        /// 获取或设置商品列表。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("product_infos")]
                                        [System.Text.Json.Serialization.JsonPropertyName("product_infos")]
                                        public List<Types.Product>? ProductList { get; set; }

                                        /// <summary>
                                        /// 获取或设置发货地址信息。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("delivery_address")]
                                        [System.Text.Json.Serialization.JsonPropertyName("delivery_address")]
                                        public Address? DeliveryAddress { get; set; }

                                        /// <summary>
                                        /// 获取或设置 B 段运单列表
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("extra_logistics_info")]
                                        [System.Text.Json.Serialization.JsonPropertyName("extra_logistics_info")]
                                        public List<Types.ExtraLogistics>? ExtraLogisticsList { get; set; }
                                    }

                                    public class Address : ChannelsECMerchantAddressGetResponse.Types.AddressDetail.Types.Address
                                    {
                                        public static class Types
                                        {
                                            public class TelNumberExtendedInfo
                                            {
                                                /// <summary>
                                                /// 获取或设置脱敏手机号。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("real_tel_number")]
                                                [System.Text.Json.Serialization.JsonPropertyName("real_tel_number")]
                                                public string? RealTelNumber { get; set; }

                                                /// <summary>
                                                /// 获取或设置虚拟号码。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("virtual_tel_number")]
                                                [System.Text.Json.Serialization.JsonPropertyName("virtual_tel_number")]
                                                public string? VirtualTelNumber { get; set; }

                                                /// <summary>
                                                /// 获取或设置主动兑换的虚拟号码过期时间戳。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("virtual_tel_expire_time")]
                                                [System.Text.Json.Serialization.JsonPropertyName("virtual_tel_expire_time")]
                                                public long? VirtualTelNumberExpireTimestamp { get; set; }

                                                /// <summary>
                                                /// 获取或设置主动兑换虚拟号码次数。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("get_virtual_tel_cnt")]
                                                [System.Text.Json.Serialization.JsonPropertyName("get_virtual_tel_cnt")]
                                                public int? GetVirtualTelNumberCount { get; set; }
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置当前店铺下一个唯一的用户收货地址标识。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("hash_code")]
                                        [System.Text.Json.Serialization.JsonPropertyName("hash_code")]
                                        public string? HashCode { get; set; }

                                        /// <summary>
                                        /// 获取或设置虚拟号码。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("virtual_order_tel_number")]
                                        [System.Text.Json.Serialization.JsonPropertyName("virtual_order_tel_number")]
                                        public string? VirtualTelNumber { get; set; }

                                        /// <summary>
                                        /// 获取或设置是否使用虚拟号码。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("use_tel_number")]
                                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                                        [System.Text.Json.Serialization.JsonPropertyName("use_tel_number")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                                        public bool? IsVirtualTelNumber { get; set; }

                                        /// <summary>
                                        /// 获取或设置额外的联系方式信息。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("tel_number_ext_info")]
                                        [System.Text.Json.Serialization.JsonPropertyName("tel_number_ext_info")]
                                        public Types.TelNumberExtendedInfo? TelNumberExtendedInfo { get; set; }
                                    }

                                    public class QualityInspectInfo
                                    {
                                        /// <summary>
                                        /// 获取或设置质检状态。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("inspect_status")]
                                        [System.Text.Json.Serialization.JsonPropertyName("inspect_status")]
                                        public int InspectStatus { get; set; }
                                    }

                                    public class Recharge
                                    {
                                        /// <summary>
                                        /// 获取或设置账号充值类型。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("account_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("account_type")]
                                        public string? AccountType { get; set; }

                                        /// <summary>
                                        /// 获取或设置虚拟商品充值账号。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("account_no")]
                                        [System.Text.Json.Serialization.JsonPropertyName("account_no")]
                                        public string? AccountNumber { get; set; }

                                        /// <summary>
                                        /// 获取或设置用户的微信 OpenId。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("wx_openid")]
                                        [System.Text.Json.Serialization.JsonPropertyName("wx_openid")]
                                        public string? WxOpenId { get; set; }
                                    }
                                }

                                /// <summary>
                                /// 获取或设置发货方式。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("deliver_method")]
                                [System.Text.Json.Serialization.JsonPropertyName("deliver_method")]
                                public int DeliverMethod { get; set; }

                                /// <summary>
                                /// 获取或设置地址信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("address_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("address_info")]
                                public Types.Address? Address { get; set; }

                                /// <summary>
                                /// 获取或设置用户下单后申请修改的地址信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("address_under_review")]
                                [System.Text.Json.Serialization.JsonPropertyName("address_under_review")]
                                public Types.Address? AddressUnderReview { get; set; }

                                /// <summary>
                                /// 获取或设置发货商品信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("delivery_product_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("delivery_product_info")]
                                public List<Types.DeliveryProduct>? DeliveryProductList { get; set; }

                                /// <summary>
                                /// 获取或设置发货时效类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("delivery_time_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("delivery_time_type")]
                                public int? DeliveryTimeType { get; set; }

                                /// <summary>
                                /// 获取或设置预计发货时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("predict_delivery_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("predict_delivery_time")]
                                public long? PredictDeliveryTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置配送完成时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("ship_done_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("ship_done_time")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long? ShippingDoneTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置修改地址申请时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("address_apply_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("address_apply_time")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long? AddressApplyTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置电子面单代发订单密文。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("ewaybill_order_code")]
                                [System.Text.Json.Serialization.JsonPropertyName("ewaybill_order_code")]
                                public string? EWaybillOrderCode { get; set; }

                                /// <summary>
                                /// 获取或设置订单质检类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("quality_inspect_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("quality_inspect_type")]
                                public int? QualityInspectType { get; set; }

                                /// <summary>
                                /// 获取或设置订单质检信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("quality_inspect_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("quality_inspect_info")]
                                public Types.QualityInspectInfo? QualityInspectInfo { get; set; }

                                /// <summary>
                                /// 获取或设置虚拟商品充值账户信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("recharge_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("recharge_info")]
                                public Types.Recharge? Recharge { get; set; }

                                /// <summary>
                                /// 获取或设置代发标记。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("dropship_flag")]
                                [System.Text.Json.Serialization.JsonPropertyName("dropship_flag")]
                                public int? DropshipFlag { get; set; }

                                /// <summary>
                                /// 获取或设置同城发货标记。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("intracity_delivery_flag")]
                                [System.Text.Json.Serialization.JsonPropertyName("intracity_delivery_flag")]
                                public int? IntracityDeliveryFlag { get; set; }

                                /// <summary>
                                /// 获取或设置物流履约方式。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("express_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("express_type")]
                                public int? ExpressType { get; set; }
                            }

                            public class Coupon
                            {
                                /// <summary>
                                /// 获取或设置用户优惠券 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("user_coupon_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("user_coupon_id")]
                                public string? UserCouponId { get; set; }
                            }

                            public class Extra
                            {
                                /// <summary>
                                /// 获取或设置用户备注。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("customer_notes")]
                                [System.Text.Json.Serialization.JsonPropertyName("customer_notes")]
                                public string? CustomerNotes { get; set; }

                                /// <summary>
                                /// 获取或设置商家备注。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("merchant_notes")]
                                [System.Text.Json.Serialization.JsonPropertyName("merchant_notes")]
                                public string? MerchantNotes { get; set; }

                                /// <summary>
                                /// 获取或设置确认收货时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("confirm_receipt_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("confirm_receipt_time")]
                                public long? ConfirmReceiptTimestamp { get; set; }

                                /// <summary>
                                /// 获取或设置视频号 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("finder_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("finder_id")]
                                public string? FinderId { get; set; }

                                /// <summary>
                                /// 获取或设置直播 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("live_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("live_id")]
                                public string? LiveId { get; set; }

                                /// <summary>
                                /// 获取或设置订单场景。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("order_scene")]
                                [System.Text.Json.Serialization.JsonPropertyName("order_scene")]
                                public int? OrderScene { get; set; }

                                /// <summary>
                                /// 获取或设置会员权益 SessionId。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("vip_order_session_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("vip_order_session_id")]
                                public string? VipOrderSessionId { get; set; }

                                /// <summary>
                                /// 获取或设置佣金单生成进度。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("commission_handling_progress")]
                                [System.Text.Json.Serialization.JsonPropertyName("commission_handling_progress")]
                                public int? CommissionHandlingProgress { get; set; }

                                /// <summary>
                                /// 获取或设置商家备注颜色类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("merchant_notes_tag_color")]
                                [System.Text.Json.Serialization.JsonPropertyName("merchant_notes_tag_color")]
                                public int? MerchantNotesTagColorType { get; set; }
                            }

                            public class Commission
                            {
                                /// <summary>
                                /// 获取或设置 SKU ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long SKUId { get; set; }

                                /// <summary>
                                /// 获取或设置分账方昵称。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("nickname")]
                                [System.Text.Json.Serialization.JsonPropertyName("nickname")]
                                public string? Nickname { get; set; }

                                /// <summary>
                                /// 获取或设置分账方类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("type")]
                                [System.Text.Json.Serialization.JsonPropertyName("type")]
                                public int Type { get; set; }

                                /// <summary>
                                /// 获取或设置分账状态。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("status")]
                                [System.Text.Json.Serialization.JsonPropertyName("status")]
                                public int Status { get; set; }

                                /// <summary>
                                /// 获取或设置分账金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("amount")]
                                [System.Text.Json.Serialization.JsonPropertyName("amount")]
                                public int Amount { get; set; }

                                /// <summary>
                                /// 获取或设置达人视频号 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("finder_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("finder_id")]
                                public string? FinderId { get; set; }

                                /// <summary>
                                /// 获取或设置达人 OpenFinderId。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("openfinderid")]
                                [System.Text.Json.Serialization.JsonPropertyName("openfinderid")]
                                public string? OpenFinderId { get; set; }

                                /// <summary>
                                /// 获取或设置带货达人 OpenTalentId。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("talent_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("talent_id")]
                                public string? TalentId { get; set; }

                                /// <summary>
                                /// 获取或设置带货机构 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("agency_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("agency_id")]
                                public string? AgencyId { get; set; }
                            }

                            public class Settlement
                            {
                                /// <summary>
                                /// 获取或设置预计技术服务费（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("predict_commission_fee")]
                                [System.Text.Json.Serialization.JsonPropertyName("predict_commission_fee")]
                                public int PredictCommissionFee { get; set; }

                                /// <summary>
                                /// 获取或设置实际技术服务费（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("commission_fee")]
                                [System.Text.Json.Serialization.JsonPropertyName("commission_fee")]
                                public int? CommissionFee { get; set; }

                                /// <summary>
                                /// 获取或设置预计人气卡返佣金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("predict_wecoin_commission")]
                                [System.Text.Json.Serialization.JsonPropertyName("predict_wecoin_commission")]
                                public int? PredictWecoinCommission { get; set; }

                                /// <summary>
                                /// 获取或设置实际人气卡返佣金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("wecoin_commission")]
                                [System.Text.Json.Serialization.JsonPropertyName("wecoin_commission")]
                                public int? WecoinCommission { get; set; }

                                /// <summary>
                                /// 获取或设置结算时间戳。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("settle_time")]
                                [System.Text.Json.Serialization.JsonPropertyName("settle_time")]
                                public long? SettleTimestamp { get; set; }
                            }

                            public class Sharer
                            {
                                /// <summary>
                                /// 获取或设置分享员的 OpenId。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sharer_openid")]
                                [System.Text.Json.Serialization.JsonPropertyName("sharer_openid")]
                                public string? SharerOpenId { get; set; }

                                /// <summary>
                                /// 获取或设置分享员的 UnionId。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sharer_unionid")]
                                [System.Text.Json.Serialization.JsonPropertyName("sharer_unionid")]
                                public string? SharerUnionId { get; set; }

                                /// <summary>
                                /// 获取或设置分享员类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sharer_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("sharer_type")]
                                public int SharerType { get; set; }

                                /// <summary>
                                /// 获取或设置分享场景。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("share_scene")]
                                [System.Text.Json.Serialization.JsonPropertyName("share_scene")]
                                public int ShareScene { get; set; }

                                /// <summary>
                                /// 获取或设置解析完成度。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("handling_progress")]
                                [System.Text.Json.Serialization.JsonPropertyName("handling_progress")]
                                public int HandlingProgress { get; set; }
                            }

                            public class SKUSharer : Sharer
                            {
                                /// <summary>
                                /// 获取或设置 SKU ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long SKUId { get; set; }

                                /// <summary>
                                /// 获取或设置是否来自企微分享。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("from_wecom")]
                                [System.Text.Json.Serialization.JsonPropertyName("from_wecom")]
                                public bool IsFromWecom { get; set; }
                            }

                            public class AgentFinder
                            {
                                /// <summary>
                                /// 获取或设置授权视频号 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("agent_finder_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("agent_finder_id")]
                                public string? AgentFinderId { get; set; }

                                /// <summary>
                                /// 获取或设置授权视频号昵称。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("agent_finder_nickname")]
                                [System.Text.Json.Serialization.JsonPropertyName("agent_finder_nickname")]
                                public string? AgentFinderNickname { get; set; }
                            }

                            public class Source
                            {
                                /// <summary>
                                /// 获取或设置 SKU ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                public long SKUId { get; set; }

                                /// <summary>
                                /// 获取或设置账号关联类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sale_channel")]
                                [System.Text.Json.Serialization.JsonPropertyName("sale_channel")]
                                public int SaleChannel { get; set; }

                                /// <summary>
                                /// 获取或设置带货账号类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("account_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("account_type")]
                                public int AccountType { get; set; }

                                /// <summary>
                                /// 获取或设置带货账号 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("account_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("account_id")]
                                public string? AccountId { get; set; }

                                /// <summary>
                                /// 获取或设置带货账号昵称。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("account_nickname")]
                                [System.Text.Json.Serialization.JsonPropertyName("account_nickname")]
                                public string? AccountNickname { get; set; }

                                /// <summary>
                                /// 获取或设置带货内容类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("content_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("content_type")]
                                public int ContentType { get; set; }

                                /// <summary>
                                /// 获取或设置带货内容 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("content_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("content_id")]
                                public string? ContentId { get; set; }

                                /// <summary>
                                /// 获取或设置自营推客推广的带货机构 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("promoter_head_supplier_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("promoter_head_supplier_id")]
                                public string? PromoterHeadSupplierId { get; set; }

                                /// <summary>
                                /// 获取或设置公众号 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("original_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("original_id")]
                                public string? OriginalId { get; set; }
                            }

                            public class Refund
                            {
                                /// <summary>
                                /// 获取或设置退还运费金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("refund_freight")]
                                [System.Text.Json.Serialization.JsonPropertyName("refund_freight")]
                                public int? RefundFreight { get; set; }
                            }

                            public class GreetingCard
                            {
                                /// <summary>
                                /// 获取或设置贺卡落款。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("giver_name")]
                                [System.Text.Json.Serialization.JsonPropertyName("giver_name")]
                                public string? GiverName { get; set; }

                                /// <summary>
                                /// 获取或设置贺卡称谓。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("receiver_name")]
                                [System.Text.Json.Serialization.JsonPropertyName("receiver_name")]
                                public string? ReceiverName { get; set; }

                                /// <summary>
                                /// 获取或设置贺卡内容。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("greeting_message")]
                                [System.Text.Json.Serialization.JsonPropertyName("greeting_message")]
                                public string? GreetingMessage { get; set; }
                            }

                            public class CustomInfo
                            {
                                /// <summary>
                                /// 获取或设置定制类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("custom_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("custom_type")]
                                public int CustomType { get; set; }

                                /// <summary>
                                /// 获取或设置定制图片 URL。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("custom_img_url")]
                                [System.Text.Json.Serialization.JsonPropertyName("custom_img_url")]
                                public string? CustomImageUrl { get; set; }

                                /// <summary>
                                /// 获取或设置定制预览图片 URL。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("custom_preview_img_url")]
                                [System.Text.Json.Serialization.JsonPropertyName("custom_preview_img_url")]
                                public string? CustomPreviewImageUrl { get; set; }

                                /// <summary>
                                /// 获取或设置定制文字。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("custom_word")]
                                [System.Text.Json.Serialization.JsonPropertyName("custom_word")]
                                public string? CustomWord { get; set; }
                            }

                            public class GuideInfo
                            {
                                public static class Types
                                {
                                    public class WecomGuideInfo
                                    {
                                        /// <summary>
                                        /// 获取或设置 SKU ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("sku_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                                        public long SKUId { get; set; }

                                        /// <summary>
                                        /// 获取或设置企微 CorpId。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("corp_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("corp_id")]
                                        public string? CorpId { get; set; }

                                        /// <summary>
                                        /// 获取或设置企微 UserId。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("user_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("user_id")]
                                        public string? UserId { get; set; }

                                        /// <summary>
                                        /// 获取或设置工号。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("staff_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("staff_id")]
                                        public string? StaffId { get; set; }

                                        /// <summary>
                                        /// 获取或设置视频号昵称。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("finder_nickname")]
                                        [System.Text.Json.Serialization.JsonPropertyName("finder_nickname")]
                                        public string? FinderNickname { get; set; }

                                        /// <summary>
                                        /// 获取或设置分享时间戳。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("share_time")]
                                        [System.Text.Json.Serialization.JsonPropertyName("share_time")]
                                        public long ShareTimestamp { get; set; }

                                        /// <summary>
                                        /// 获取或设置备注。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("remark")]
                                        [System.Text.Json.Serialization.JsonPropertyName("remark")]
                                        public string? Remark { get; set; }
                                    }
                                }

                                /// <summary>
                                /// 获取或设置企微导购列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("wecom_guide_infos")]
                                [System.Text.Json.Serialization.JsonPropertyName("wecom_guide_infos")]
                                public List<Types.WecomGuideInfo>? WecomGuideList { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置商品列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_infos")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_infos")]
                        public List<Types.Product>? ProductList { get; set; }

                        /// <summary>
                        /// 获取或设置支付信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_info")]
                        public Types.PayInfo? PayInfo { get; set; }

                        /// <summary>
                        /// 获取或设置金额信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("price_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("price_info")]
                        public Types.PriceInfo? PriceInfo { get; set; }

                        /// <summary>
                        /// 获取或设置快递信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("delivery_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("delivery_info")]
                        public Types.Delivery? Delivery { get; set; }

                        /// <summary>
                        /// 获取或设置优惠券信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("coupon_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("coupon_info")]
                        public Types.Coupon? Coupon { get; set; }

                        /// <summary>
                        /// 获取或设置扩展信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("ext_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("ext_info")]
                        public Types.Extra? Extra { get; set; }

                        /// <summary>
                        /// 获取或设置佣金信息列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("commission_infos")]
                        [System.Text.Json.Serialization.JsonPropertyName("commission_infos")]
                        public List<Types.Commission>? CommissionList { get; set; }

                        /// <summary>
                        /// 获取或设置结算信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("settle_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("settle_info")]
                        public Types.Settlement? Settlement { get; set; }

                        /// <summary>
                        /// 获取或设置分享员信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("sharer_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("sharer_info")]
                        public Types.Sharer? Sharer { get; set; }

                        /// <summary>
                        /// 获取或设置 SKU 分享员信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("sku_sharer_infos")]
                        [System.Text.Json.Serialization.JsonPropertyName("sku_sharer_infos")]
                        public List<Types.SKUSharer>? SKUSharerList { get; set; }

                        /// <summary>
                        /// 获取或设置授权账号信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("agent_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("agent_info")]
                        public Types.AgentFinder? AgentFinder { get; set; }

                        /// <summary>
                        /// 获取或设置订单来源列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("source_infos")]
                        [System.Text.Json.Serialization.JsonPropertyName("source_infos")]
                        public List<Types.Source>? SourceList { get; set; }

                        /// <summary>
                        /// 获取或设置退款信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_info")]
                        public Types.Refund? Refund { get; set; }

                        /// <summary>
                        /// 获取或设置需代写的商品贺卡信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("greeting_card_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("greeting_card_info")]
                        public Types.GreetingCard? GreetingCard { get; set; }

                        /// <summary>
                        /// 获取或设置商品定制信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("custom_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("custom_info")]
                        public Types.CustomInfo? CustomInfo { get; set; }

                        /// <summary>
                        /// 获取或设置订单导购信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("guide_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("guide_info")]
                        public Types.GuideInfo? GuideInfo { get; set; }
                    }

                    public class AftersaleDetail
                    {
                        public static class Types
                        {
                            public class AftersaleOrder
                            {
                                /// <summary>
                                /// 获取或设置售后单 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("aftersale_order_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("aftersale_order_id")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                public string? AftersaleOrderId { get; set; }

                                /// <summary>
                                /// 获取或设置售后单状态。
                                /// </summary>
                                [Obsolete("相关接口或字段于 2025-02-07 下线。")]
                                [Newtonsoft.Json.JsonProperty("status")]
                                [System.Text.Json.Serialization.JsonPropertyName("status")]
                                public int Status { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置售后单列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("aftersale_order_list")]
                        [System.Text.Json.Serialization.JsonPropertyName("aftersale_order_list")]
                        public List<Types.AftersaleOrder>? AftersaleOrderList { get; set; }

                        /// <summary>
                        /// 获取或设置正在售后流程中的售后单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("on_aftersale_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("on_aftersale_order_cnt")]
                        public int OnAftersaleOrderCount { get; set; }
                    }

                    public class PresentOrderInfo
                    {
                        /// <summary>
                        /// 获取或设置礼物订单类型。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("present_send_type")]
                        [System.Text.Json.Serialization.JsonPropertyName("present_send_type")]
                        public int PresentSendType { get; set; }

                        /// <summary>
                        /// 获取或设置礼物订单 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("present_order_id_str")]
                        [System.Text.Json.Serialization.JsonPropertyName("present_order_id_str")]
                        public string? PresentOrderId { get; set; }

                        /// <summary>
                        /// 获取或设置礼物订单留言。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("present_note")]
                        [System.Text.Json.Serialization.JsonPropertyName("present_note")]
                        public string? PresentNote { get; set; }

                        /// <summary>
                        /// 获取或设置礼物订单赠送者 OpenId。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("present_giver_openid")]
                        [System.Text.Json.Serialization.JsonPropertyName("present_giver_openid")]
                        public string? PresentGiverOpenId { get; set; }

                        /// <summary>
                        /// 获取或设置礼物订单赠送者 UnionId。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("present_giver_unionid")]
                        [System.Text.Json.Serialization.JsonPropertyName("present_giver_unionid")]
                        public string? PresentGiverUnionId { get; set; }

                        /// <summary>
                        /// 获取或设置是否付款。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("is_b2c_free_present")]
                        [System.Text.Json.Serialization.JsonPropertyName("is_b2c_free_present")]
                        public bool IsB2CFreePresent { get; set; }

                        /// <summary>
                        /// 获取或设置收礼人补付的运费（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("extra_freight")]
                        [System.Text.Json.Serialization.JsonPropertyName("extra_freight")]
                        public int ExtraFreight { get; set; }
                    }

                    public class IntraCityOrderInfo
                    {
                        /// <summary>
                        /// 获取或设置门店 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("shop_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("shop_id")]
                        public string? ShopId { get; set; }

                        /// <summary>
                        /// 获取或设置配送类型。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("predict_arrive_time_type")]
                        [System.Text.Json.Serialization.JsonPropertyName("predict_arrive_time_type")]
                        public int PredictArriveTimeType { get; set; }

                        /// <summary>
                        /// 获取或设置预计送达开始时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("predict_arrive_start_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("predict_arrive_start_time")]
                        public long PredictArriveStartTimestamp { get; set; }

                        /// <summary>
                        /// 获取或设置预计送达结束时间戳。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("predict_arrive_end_time")]
                        [System.Text.Json.Serialization.JsonPropertyName("predict_arrive_end_time")]
                        public long PredictArriveEndTimestamp { get; set; }
                    }

                    public class UserInfo
                    {
                        /// <summary>
                        /// 获取或设置用户昵称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("nickname")]
                        [System.Text.Json.Serialization.JsonPropertyName("nickname")]
                        public string? Nickname { get; set; }

                        /// <summary>
                        /// 获取或设置用户头像 URL。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("head_img_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("head_img_url")]
                        public string? HeadImageUrl { get; set; }
                    }

                    public class RiskInfo
                    {
                        public static class Types
                        {
                            public class Risk
                            {
                                /// <summary>
                                /// 获取或设置风控类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("risk_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("risk_type")]
                                public int Type { get; set; }

                                /// <summary>
                                /// 获取或设置风控状态。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("risk_status")]
                                [System.Text.Json.Serialization.JsonPropertyName("risk_status")]
                                public int Status { get; set; }

                                /// <summary>
                                /// 获取或设置风控信息描述。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("risk_desc")]
                                [System.Text.Json.Serialization.JsonPropertyName("risk_desc")]
                                public string? Description { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置风控信息列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("risk_items")]
                        [System.Text.Json.Serialization.JsonPropertyName("risk_items")]
                        public List<Types.Risk>? RiskList { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置订单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_id")]
                [System.Text.Json.Serialization.JsonPropertyName("order_id")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                public string? OrderId { get; set; }

                /// <summary>
                /// 获取或设置订单状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置订单详细信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_detail")]
                [System.Text.Json.Serialization.JsonPropertyName("order_detail")]
                public Types.OrderDetail? OrderDetail { get; set; }

                /// <summary>
                /// 获取或设置售后详细信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("aftersale_detail")]
                [System.Text.Json.Serialization.JsonPropertyName("aftersale_detail")]
                public Types.AftersaleDetail? AftersaleDetail { get; set; }

                /// <summary>
                /// 获取或设置下单用户 OpenId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("openid")]
                [System.Text.Json.Serialization.JsonPropertyName("openid")]
                public string? OpenId { get; set; }

                /// <summary>
                /// 获取或设置下单用户 UnionId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("unionid")]
                [System.Text.Json.Serialization.JsonPropertyName("unionid")]
                public string? UnionId { get; set; }

                /// <summary>
                /// 获取或设置创建时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("create_time")]
                [System.Text.Json.Serialization.JsonPropertyName("create_time")]
                public long CreateTimestamp { get; set; }

                /// <summary>
                /// 获取或设置更新时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("update_time")]
                [System.Text.Json.Serialization.JsonPropertyName("update_time")]
                public long UpdateTimestamp { get; set; }

                /// <summary>
                /// 获取或设置是否礼物订单。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_present")]
                [System.Text.Json.Serialization.JsonPropertyName("is_present")]
                public bool IsPresent { get; set; }

                /// <summary>
                /// 获取或设置礼物订单类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("present_send_type")]
                [System.Text.Json.Serialization.JsonPropertyName("present_send_type")]
                public int? PresentSendType { get; set; }

                /// <summary>
                /// 获取或设置礼物订单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("present_order_id_str")]
                [System.Text.Json.Serialization.JsonPropertyName("present_order_id_str")]
                public string? PresentOrderId { get; set; }

                /// <summary>
                /// 获取或设置礼物订单留言。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("present_note")]
                [System.Text.Json.Serialization.JsonPropertyName("present_note")]
                public string? PresentNote { get; set; }

                /// <summary>
                /// 获取或设置礼物订单赠送者 OpenId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("present_giver_openid")]
                [System.Text.Json.Serialization.JsonPropertyName("present_giver_openid")]
                public string? PresentGiverOpenId { get; set; }

                /// <summary>
                /// 获取或设置礼物订单赠送者 UnionId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("present_giver_unionid")]
                [System.Text.Json.Serialization.JsonPropertyName("present_giver_unionid")]
                public string? PresentGiverUnionId { get; set; }

                /// <summary>
                /// 获取或设置礼物订单信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_present_info")]
                [System.Text.Json.Serialization.JsonPropertyName("order_present_info")]
                public Types.PresentOrderInfo? PresentOrderInfo { get; set; }

                /// <summary>
                /// 获取或设置是否为闪购订单。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_flash_sale_order")]
                [System.Text.Json.Serialization.JsonPropertyName("is_flash_sale_order")]
                public bool IsFlashSaleOrder { get; set; }

                /// <summary>
                /// 获取或设置是否为心智品订单。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_mind_product_order")]
                [System.Text.Json.Serialization.JsonPropertyName("is_mind_product_order")]
                public bool IsMindProductOrder { get; set; }

                /// <summary>
                /// 获取或设置同城订单信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("intra_city_order_info")]
                [System.Text.Json.Serialization.JsonPropertyName("intra_city_order_info")]
                public Types.IntraCityOrderInfo? IntraCityOrderInfo { get; set; }

                /// <summary>
                /// 获取或设置本地生活订单预约状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("voucher_order_status")]
                [System.Text.Json.Serialization.JsonPropertyName("voucher_order_status")]
                public int? VoucherOrderStatus { get; set; }

                /// <summary>
                /// 获取或设置用户信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("user_info")]
                [System.Text.Json.Serialization.JsonPropertyName("user_info")]
                public Types.UserInfo? UserInfo { get; set; }

                /// <summary>
                /// 获取或设置风控信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("risk_info")]
                [System.Text.Json.Serialization.JsonPropertyName("risk_info")]
                public Types.RiskInfo? RiskInfo { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置订单信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("order")]
        [System.Text.Json.Serialization.JsonPropertyName("order")]
        public Types.Order? Order { get; set; }
    }
}
