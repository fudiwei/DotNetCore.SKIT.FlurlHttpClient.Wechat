namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/order/supplyorder/supplier/search 接口的响应。</para>
    /// </summary>
    public class ChannelsECOrderSupplyOrderSupplierSearchResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Pagination : ChannelsECOrderSupplyOrderListResponse.Types.Pagination
            {
            }
        }

        /// <summary>
        /// 获取或设置供货单 ID 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("supply_order_id_list")]
        [System.Text.Json.Serialization.JsonPropertyName("supply_order_id_list")]
        public List<string>? SupplyOrderIdList { get; set; }

        /// <summary>
        /// 获取或设置总数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("total")]
        [System.Text.Json.Serialization.JsonPropertyName("total")]
        public int TotalCount { get; set; }

        /// <summary>
        /// 获取或设置是否还有更多。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("has_more")]
        [System.Text.Json.Serialization.JsonPropertyName("has_more")]
        public bool HasMore { get; set; }

        /// <summary>
        /// 获取或设置下一页分页信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("next_page")]
        [System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public Types.Pagination? NextPagination { get; set; }
    }
}
