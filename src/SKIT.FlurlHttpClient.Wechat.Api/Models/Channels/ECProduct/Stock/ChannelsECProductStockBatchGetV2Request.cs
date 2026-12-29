namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/product/stock/batchgetv2 接口的请求。</para>
    /// </summary>
    public class ChannelsECProductStockBatchGetV2Request : WechatApiRequest, IInferable<ChannelsECProductStockBatchGetV2Request, ChannelsECProductStockBatchGetV2Response>
    {
        /// <summary>
        /// 获取或设置商品 ID 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("product_id")]
        [System.Text.Json.Serialization.JsonPropertyName("product_id")]
        public List<long>? ProductIdList { get; set; }
    }
}
