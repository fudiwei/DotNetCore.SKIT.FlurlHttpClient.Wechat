namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/order/supplyorder/supplier/search 接口的请求。</para>
    /// </summary>
    public class ChannelsECOrderSupplyOrderSupplierSearchRequest : WechatApiRequest, IInferable<ChannelsECOrderSupplyOrderSupplierSearchRequest, ChannelsECOrderSupplyOrderSupplierSearchResponse>
    {
        public static class Types
        {
            public class SearchCondition : ChannelsECOrderSupplyOrderSearchRequest.Types.__zz__SearchCondition
            {
                public static class Types
                {
                    public class TimeRange : ChannelsECOrderSupplyOrderListRequest.Types.TimeRange
                    {
                    }
                }

                /// <summary>
                /// 获取或设置小店 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("shop_appid")]
                [System.Text.Json.Serialization.JsonPropertyName("shop_appid")]
                public string? ShopAppId { get; set; }

                /// <summary>
                /// 获取或设置小店名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("shop_appname")]
                [System.Text.Json.Serialization.JsonPropertyName("shop_appname")]
                public string? ShopName { get; set; }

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
