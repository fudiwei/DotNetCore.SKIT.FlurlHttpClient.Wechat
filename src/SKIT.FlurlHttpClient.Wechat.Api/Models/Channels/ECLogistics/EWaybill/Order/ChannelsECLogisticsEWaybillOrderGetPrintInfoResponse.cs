namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/logistics/ewaybill/biz/order/getprintinfo 接口的响应。</para>
    /// </summary>
    public class ChannelsECLogisticsEWaybillOrderGetPrintInfoResponse : WechatApiResponse
    {
        /// <summary>
        /// 获取或设置电子面单打印报文。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("print_info")]
        [System.Text.Json.Serialization.JsonPropertyName("print_info")]
        public string? PrintInfo { get; set; }
    }
}
