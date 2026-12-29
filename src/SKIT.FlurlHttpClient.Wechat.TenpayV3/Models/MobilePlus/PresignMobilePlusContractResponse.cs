namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /mobileplus/contract/presign 接口的响应。</para>
    /// </summary>
    public class PresignMobilePlusContractResponse : WechatTenpayResponse
    {
        /// <summary>
        /// 获取或设置预签约码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("pre_sign_token")]
        [System.Text.Json.Serialization.JsonPropertyName("pre_sign_token")]
        public string? PresignToken { get; set; }
    }
}
