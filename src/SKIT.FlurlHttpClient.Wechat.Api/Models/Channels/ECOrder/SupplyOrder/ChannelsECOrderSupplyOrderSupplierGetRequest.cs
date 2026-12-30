namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/order/supplyorder/supplier/get 接口的请求。</para>
    /// </summary>
    public class ChannelsECOrderSupplyOrderSupplierGetRequest : WechatApiRequest, IInferable<ChannelsECOrderSupplyOrderSupplierGetRequest, ChannelsECOrderSupplyOrderSupplierGetResponse>
    {
        /// <summary>
        /// 获取或设置供货单 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("supply_order_id")]
        [System.Text.Json.Serialization.JsonPropertyName("supply_order_id")]
        public string? SupplyOrderId { get; set; }
    }
}
