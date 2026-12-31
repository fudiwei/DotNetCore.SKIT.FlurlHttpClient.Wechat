namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Events
{
    /// <summary>
    /// <para>表示 "INSURANCE_POLICY_MANAGEMENT.PENDING_UPLOAD_QUERY" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4039831711 ]]> <br/>
    /// <![CDATA[ https://pay.weixin.qq.com/doc/v3/merchant/4039831769 ]]>
    /// </para>
    /// </summary>
    public class InsurancePolicyManagementFeedbackResource : WechatTenpayEvent.Meta.IDecryptedResource
    {
        /// <summary>
        /// 获取或设置返回状态码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("code")]
        [System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// 获取或设置保单反馈原因。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("feedback_reason")]
        [System.Text.Json.Serialization.JsonPropertyName("feedback_reason")]
        public string? FeedbackReason { get; set; }
    }
}
