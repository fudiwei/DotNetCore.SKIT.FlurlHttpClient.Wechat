namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Events
{
    /// <summary>
    /// <para>表示 "INSURANCE_POLICY_MANAGEMENT.GRANTED" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4016943540 ]]> <br/>
    /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4022481166 ]]>
    /// </para>
    /// </summary>
    public class InsurancePolicyManagementAuthorizationResource : WechatTenpayEvent.Meta.IDecryptedResource
    {
        /// <summary>
        /// 获取或设置微信商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("mchid")]
        public string? MerchantId { get; set; }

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
    }
}
