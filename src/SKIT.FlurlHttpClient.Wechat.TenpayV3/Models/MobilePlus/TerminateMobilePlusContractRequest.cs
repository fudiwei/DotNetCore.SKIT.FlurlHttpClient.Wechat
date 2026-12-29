namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /mobileplus/contract/terminatecontract 接口的请求。</para>
    /// </summary>
    public class TerminateMobilePlusContractRequest : WechatTenpayRequest
    {
        /// <summary>
        /// 获取或设置用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("openid")]
        [System.Text.Json.Serialization.JsonPropertyName("openid")]
        public string? OpenId { get; set; }

        /// <summary>
        /// 获取或设置签约协议号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("contract_no")]
        [System.Text.Json.Serialization.JsonPropertyName("contract_no")]
        public string? ContractNumber { get; set; }

        /// <summary>
        /// 获取或设置解约场景。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("terminate_scene")]
        [System.Text.Json.Serialization.JsonPropertyName("terminate_scene")]
        public string? TerminateScene { get; set; }
    }
}
