namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /inspolicymgr/user-pay/authorizations 接口的请求。</para>
    /// </summary>
    public class CreateInsurancePolicyManagerUserPayAuthorizationRequest : WechatTenpayRequest
    {
        /// <summary>
        /// 获取或设置微信 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置商户保单编号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_insurance_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_insurance_no")]
        public string? OutInsuranceNumber { get; set; }

        /// <summary>
        /// 获取或设置用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("openid")]
        [System.Text.Json.Serialization.JsonPropertyName("openid")]
        public string? OpenId { get; set; }

        /// <summary>
        /// 获取或设置商户订单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_trade_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_trade_no")]
        public string? OutTradeNumber { get; set; }

        /// <summary>
        /// 获取或设置保险名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("insurance_name")]
        [System.Text.Json.Serialization.JsonPropertyName("insurance_name")]
        public string? InsuranceName { get; set; }

        /// <summary>
        /// 获取或设置收款方商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payee_mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("payee_mchid")]
        public string? PayeeMerchantId { get; set; }

        /// <summary>
        /// 获取或设置收款方微信 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payee_appid")]
        [System.Text.Json.Serialization.JsonPropertyName("payee_appid")]
        public string? PayeeAppId { get; set; }

        /// <summary>
        /// 获取或设置收款方用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payee_openid")]
        [System.Text.Json.Serialization.JsonPropertyName("payee_openid")]
        public string? PayeeOpenId { get; set; }

        /// <summary>
        /// 获取或设置支付渠道。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payment_channel")]
        [System.Text.Json.Serialization.JsonPropertyName("payment_channel")]
        public string? PaymentChannel { get; set; }
    }
}
