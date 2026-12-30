namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/order/supplyorder/search 接口的请求。</para>
    /// </summary>
    public class ChannelsECOrderSupplyOrderSearchRequest : WechatApiRequest, IInferable<ChannelsECOrderSupplyOrderSearchRequest, ChannelsECOrderSupplyOrderSearchResponse>
    {
        public static class Types
        {
            public abstract class __zz__SearchCondition
            {
                /// <summary>
                /// 获取或设置订单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_id")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericStringConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("order_id")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericStringConverter))]
                public string? OrderId { get; set; }

                /// <summary>
                /// 获取或设置供货单状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int? Status { get; set; }

                /// <summary>
                /// 获取或设置快递单号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("waybill_id")]
                [System.Text.Json.Serialization.JsonPropertyName("waybill_id")]
                public string? WaybillId { get; set; }

                /// <summary>
                /// 获取或设置货品编码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_code")]
                [System.Text.Json.Serialization.JsonPropertyName("product_code")]
                public string? ProductCode { get; set; }

                /// <summary>
                /// 获取或设置货品名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("spu_name")]
                [System.Text.Json.Serialization.JsonPropertyName("spu_name")]
                public string? ProductName { get; set; }

                /// <summary>
                /// 获取或设置收件人姓名。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("user_name")]
                [System.Text.Json.Serialization.JsonPropertyName("user_name")]
                public string? UserName { get; set; }

                /// <summary>
                /// 获取或设置收件人电话号码后 4 位。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("tel_last4")]
                [System.Text.Json.Serialization.JsonPropertyName("tel_last4")]
                public string? TelNumberLast4Digits { get; set; }

                /// <summary>
                /// 获取或设置商家备注。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("merchant_notes")]
                [System.Text.Json.Serialization.JsonPropertyName("merchant_notes")]
                public string? MerchantNotes { get; set; }
            }

            public class SearchCondition : __zz__SearchCondition
            {
                public static class Types
                {
                    public class TimeRange : ChannelsECOrderListGetRequest.Types.TimeRange
                    {
                    }
                }

                /// <summary>
                /// 获取或设置供货商 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supplier_appid")]
                [System.Text.Json.Serialization.JsonPropertyName("supplier_appid")]
                public string? SupplierAppId { get; set; }

                /// <summary>
                /// 获取或设置供货商名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("supplier_appname")]
                [System.Text.Json.Serialization.JsonPropertyName("supplier_appname")]
                public string? SupplierName { get; set; }

                /// <summary>
                /// 获取或设置供货单创建时间范围信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("create_time_range")]
                [System.Text.Json.Serialization.JsonPropertyName("create_time_range")]
                public Types.TimeRange? CreateTimeRange { get; set; }

                /// <summary>
                /// 获取或设置供货单更新时间范围信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("update_time_range")]
                [System.Text.Json.Serialization.JsonPropertyName("update_time_range")]
                public Types.TimeRange? UpdateTimeRange { get; set; }

                /// <summary>
                /// 获取或设置订单下单时间范围信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_create_time_range")]
                [System.Text.Json.Serialization.JsonPropertyName("order_create_time_range")]
                public Types.TimeRange? OrderCreateTimeRange { get; set; }
            }

            public class Pagination : ChannelsECOrderSupplyOrderListRequest.Types.Pagination
            {
            }
        }

        /// <summary>
        /// 获取或设置搜索条件。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("search_condition")]
        [System.Text.Json.Serialization.JsonPropertyName("search_condition")]
        public Types.SearchCondition? SearchCondition { get; set; }

        /// <summary>
        /// 获取或设置分页信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("page_info")]
        [System.Text.Json.Serialization.JsonPropertyName("page_info")]
        public Types.Pagination? Pagination { get; set; }
    }
}
