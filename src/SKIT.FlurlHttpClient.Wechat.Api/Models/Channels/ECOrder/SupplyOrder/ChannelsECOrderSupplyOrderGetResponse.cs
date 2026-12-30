namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/order/supplyorder/get 接口的响应。</para>
    /// </summary>
    public class ChannelsECOrderSupplyOrderGetResponse : WechatApiResponse
    {
        public static class Types
        {
            public class SupplyOrder
            {
                public static class Types
                {
                    public class SupplyOrderDetail
                    {
                        public static class Types
                        {
                            public class Product
                            {
                                public static class Types
                                {
                                    public class Attribute : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.Attribute
                                    {
                                    }

                                    public class ExtraService : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.ExtraService
                                    {
                                    }

                                    public class SKUDeliverInfo : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.SKUDeliverInfo
                                    {
                                    }

                                    public class OrderProductCoupon : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.OrderProductCoupon
                                    {
                                    }

                                    public class Voucher : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.Voucher
                                    {
                                    }

                                    public class ChangeSKUInfo : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.ChangeSKUInfo
                                    {
                                    }

                                    public class LogisticsService : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Product.Types.__zz__LogisticsService
                                    {
                                    }

                                    public class SupplyOrderProduct
                                    {
                                        /// <summary>
                                        /// 获取或设置供货单 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("supply_order_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("supply_order_id")]
                                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                        public string? SupplyOrderId { get; set; }

                                        /// <summary>
                                        /// 获取或设置发货状态。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("delivery_status")]
                                        [System.Text.Json.Serialization.JsonPropertyName("delivery_status")]
                                        public int DeliveryStatus { get; set; }

                                        /// <summary>
                                        /// 获取或设置售后状态。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("aftersale_status")]
                                        [System.Text.Json.Serialization.JsonPropertyName("aftersale_status")]
                                        public int AftersaleStatus { get; set; }

                                        /// <summary>
                                        /// 获取或设置取消时间戳。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("cancel_time")]
                                        [System.Text.Json.Serialization.JsonPropertyName("cancel_time")]
                                        public long? CancelTimestamp { get; set; }

                                        /// <summary>
                                        /// 获取或设置取消原因。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("cancel_scene")]
                                        [System.Text.Json.Serialization.JsonPropertyName("cancel_scene")]
                                        public int? CancelScene { get; set; }

                                        /// <summary>
                                        /// 获取或设置发货前更换 SKU 状态。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("preshipment_change_sku_state")]
                                        [System.Text.Json.Serialization.JsonPropertyName("preshipment_change_sku_state")]
                                        public int? PreshipmentChangeSKUState { get; set; }

                                        /// <summary>
                                        /// 获取或设置供货单价（单位：分）。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("supply_price")]
                                        [System.Text.Json.Serialization.JsonPropertyName("supply_price")]
                                        public int SupplyPrice { get; set; }
                                    }
                                }

                                /// <summary>
                                /// 获取或设置商品 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("product_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                public string? ProductId { get; set; }

                                /// <summary>
                                /// 获取或设置 SKU ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_id")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                public string? SKUId { get; set; }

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
                                public int? OnAftersaleCount { get; set; }

                                /// <summary>
                                /// 获取或设置已完成售后流程的商品数量。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("finish_aftersale_sku_cnt")]
                                [System.Text.Json.Serialization.JsonPropertyName("finish_aftersale_sku_cnt")]
                                public int? FinishAftersaleCount { get; set; }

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
                                public int? MarketPrice { get; set; }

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
                                /// 获取或设置是否有优惠。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_discounted")]
                                [System.Text.Json.Serialization.JsonPropertyName("is_discounted")]
                                public bool? IsDiscounted { get; set; }

                                /// <summary>
                                /// 获取或设置商家优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("merchant_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("merchant_discounted_price")]
                                public int? MerchantDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置平台优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("platform_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("platform_discounted_price")]
                                public int? PlatformDiscountedPrice { get; set; }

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
                                /// 获取或设置国补优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("national_subsidy_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("national_subsidy_discounted_price")]
                                public int? NationalSubsidyDiscountedPrice { get; set; }

                                /// <summary>
                                /// 获取或设置会员权益优惠金额（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("vip_discounted_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("vip_discounted_price")]
                                public int? VipDiscountedPrice { get; set; }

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
                                /// 获取或设置团购优惠列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("voucher_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("voucher_list")]
                                public List<Types.Voucher>? VoucherList { get; set; }

                                /// <summary>
                                /// 获取或设置团购商品类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("voucher_product_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("voucher_product_type")]
                                public int? VoucherProductType { get; set; }

                                /// <summary>
                                /// 获取或设置是否为赠品。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("is_free_gift")]
                                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                                [System.Text.Json.Serialization.JsonPropertyName("is_free_gift")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                                public bool? IsFreeGift { get; set; }

                                /// <summary>
                                /// 获取或设置更换 SKU 信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("change_sku_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("change_sku_info")]
                                public Types.ChangeSKUInfo? ChangeSKUInfo { get; set; }

                                /// <summary>
                                /// 获取或设置供货信息。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("supply_order_product_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("supply_order_product_info")]
                                public Types.SupplyOrderProduct? SupplyOrderProduct { get; set; }
                            }

                            public class PriceInfo
                            {
                                /// <summary>
                                /// 获取或设置供货单总价（单位：分）。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("total_price")]
                                [System.Text.Json.Serialization.JsonPropertyName("total_price")]
                                public int TotalPrice { get; set; }
                            }

                            public class Delivery
                            {
                                public static class Types
                                {
                                    public class Address : ChannelsECMerchantAddressGetResponse.Types.AddressDetail.Types.Address
                                    {
                                        public static class Types
                                        {
                                            public class TelNumberExtendedInfo : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Delivery.Types.Address.Types.TelNumberExtendedInfo
                                            {
                                                /// <summary>
                                                /// 获取或设置虚拟号码延期次数。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("has_delay_times")]
                                                [System.Text.Json.Serialization.JsonPropertyName("has_delay_times")]
                                                public int? DelayTimes { get; set; }
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置国家码。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("national_code")]
                                        [System.Text.Json.Serialization.JsonPropertyName("national_code")]
                                        public string? NationalCode { get; set; }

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

                                    public class DeliveryProduct
                                    {
                                        public static class Types
                                        {
                                            public class Product : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Delivery.Types.DeliveryProduct.Types.Product
                                            {
                                            }
                                        }

                                        /// <summary>
                                        /// 获取或设置配送方式。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("deliver_type")]
                                        [System.Text.Json.Serialization.JsonPropertyName("deliver_type")]
                                        public int DeliverType { get; set; }

                                        /// <summary>
                                        /// 获取或设置快递公司编码。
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
                                        /// 获取或设置包裹中商品列表。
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
                                    }

                                    public class QualityInspectInfo : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Delivery.Types.QualityInspectInfo
                                    {
                                    }

                                    public class Recharge : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Delivery.Types.Recharge
                                    {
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
                                /// 获取或设置发货物流信息列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("delivery_product_info")]
                                [System.Text.Json.Serialization.JsonPropertyName("delivery_product_info")]
                                public List<Types.DeliveryProduct>? DeliveryProductList { get; set; }

                                /// <summary>
                                /// 获取或设置发货完成时间戳。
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
                            }

                            public class Extra : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.Extra
                            {
                                /// <summary>
                                /// 获取或设置礼物备注。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("present_notes")]
                                [System.Text.Json.Serialization.JsonPropertyName("present_notes")]
                                public string? PresentNotes { get; set; }
                            }

                            public class GreetingCard : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.GreetingCard
                            {
                            }

                            public class CustomInfo : ChannelsECOrderGetResponse.Types.Order.Types.OrderDetail.Types.CustomInfo
                            {
                            }

                            public class AftersaleOrder
                            {
                                /// <summary>
                                /// 获取或设置售后单号。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("aftersale_order_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("aftersale_order_id")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                                public string? AftersaleOrderId { get; set; }

                                /// <summary>
                                /// 获取或设置售后单状态。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("status")]
                                [System.Text.Json.Serialization.JsonPropertyName("status")]
                                public int? Status { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置商品列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_infos")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_infos")]
                        public List<Types.Product>? ProductList { get; set; }

                        /// <summary>
                        /// 获取或设置价格信息列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("price_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("price_info")]
                        public List<Types.PriceInfo>? PriceInfoList { get; set; }

                        /// <summary>
                        /// 获取或设置发货信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("delivery_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("delivery_info")]
                        public Types.Delivery? Delivery { get; set; }

                        /// <summary>
                        /// 获取或设置扩展信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("ext_info")]
                        [System.Text.Json.Serialization.JsonPropertyName("ext_info")]
                        public Types.Extra? Extra { get; set; }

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
                        /// 获取或设置运费（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("freight")]
                        [System.Text.Json.Serialization.JsonPropertyName("freight")]
                        public int FreightPrice { get; set; }

                        /// <summary>
                        /// 获取或设置售后单列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("after_sale_orders")]
                        [System.Text.Json.Serialization.JsonPropertyName("after_sale_orders")]
                        public List<Types.AftersaleOrder>? AftersaleOrderList { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置供货单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supply_order_id")]
                [System.Text.Json.Serialization.JsonPropertyName("supply_order_id")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                public string? SupplyOrderId { get; set; }

                /// <summary>
                /// 获取或设置供货单状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置供货商 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supplier_appid")]
                [System.Text.Json.Serialization.JsonPropertyName("supplier_appid")]
                public string? SupplierAppId { get; set; }

                /// <summary>
                /// 获取或设置供货商名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supplier_name")]
                [System.Text.Json.Serialization.JsonPropertyName("supplier_name")]
                public string? SupplierName { get; set; }

                /// <summary>
                /// 获取或设置小店 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("shop_appid")]
                [System.Text.Json.Serialization.JsonPropertyName("shop_appid")]
                public string? ShopAppId { get; set; }

                /// <summary>
                /// 获取或设置小店名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("shop_name")]
                [System.Text.Json.Serialization.JsonPropertyName("shop_name")]
                public string? ShopName { get; set; }

                /// <summary>
                /// 获取或设置订单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_id")]
                [System.Text.Json.Serialization.JsonPropertyName("order_id")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringReadOnlyConverter))]
                public string? OrderId { get; set; }

                /// <summary>
                /// 获取或设置供货单详情。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supply_order_detail")]
                [System.Text.Json.Serialization.JsonPropertyName("supply_order_detail")]
                public Types.SupplyOrderDetail? SupplyOrderDetail { get; set; }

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
            }
        }

        /// <summary>
        /// 获取或设置供货单信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("supply_order")]
        [System.Text.Json.Serialization.JsonPropertyName("supply_order")]
        public Types.SupplyOrder? SupplyOrder { get; set; }
    }
}
