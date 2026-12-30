namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/supplier/product/update 接口的响应。</para>
    /// </summary>
    public class ChannelsECSupplierProductUpdateResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Data : ChannelsECProductUpdateResponse.Types.Data
            {
            }
        }

        /// <summary>
        /// 获取或设置返回数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data")]
        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public Types.Data? Data { get; set; }
    }
}
