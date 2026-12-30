namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/subsidy/query_invoicing_info 接口的请求。</para>
    /// </summary>
    public class ChannelsECSubsidyQueryInvoicingInfoRequest : WechatApiRequest, IInferable<ChannelsECSubsidyQueryInvoicingInfoRequest, ChannelsECSubsidyQueryInvoicingInfoResponse>
    {
        /// <summary>
        /// 获取或设置订单 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("order_id")]
        [System.Text.Json.Serialization.JsonPropertyName("order_id")]
        public string? OrderId { get; set; }
    }
}
