namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [GET] /inspolicymgr/user-pay/authorizations/{out_insurance_no} 接口的响应。</para>
    /// </summary>
    public class GetInsurancePolicyManagerUserPayAuthorizationByOutInsuranceNumberResponse : WechatTenpayResponse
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
        /// 获取或设置保险名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("insurance_name")]
        [System.Text.Json.Serialization.JsonPropertyName("insurance_name")]
        public string? InsuranceName { get; set; }

        /// <summary>
        /// 获取或设置保单授权状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("auth_state")]
        [System.Text.Json.Serialization.JsonPropertyName("auth_state")]
        public string? AuthorizationState { get; set; }

        /// <summary>
        /// 获取或设置用户授权时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("user_auth_time")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("user_auth_time")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
        public DateTimeOffset? UserAuthorizeTime { get; set; }

        /// <summary>
        /// 获取或设置保单反馈原因。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("feedback_reason")]
        [System.Text.Json.Serialization.JsonPropertyName("feedback_reason")]
        public string? FeedbackReason { get; set; }

        /// <summary>
        /// 获取或设置商户订单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_trade_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_trade_no")]
        public string? OutTradeNumber { get; set; }

        /// <summary>
        /// 获取或设置支付渠道。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payment_channel")]
        [System.Text.Json.Serialization.JsonPropertyName("payment_channel")]
        public string? PaymentChannel { get; set; }
    }
}
