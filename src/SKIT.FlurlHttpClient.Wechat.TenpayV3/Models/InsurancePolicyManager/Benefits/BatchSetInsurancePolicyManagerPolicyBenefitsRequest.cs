namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /inspolicymgr/policies/{out_insurance_no}/benefits/batch-set 接口的请求。</para>
    /// </summary>
    public class BatchSetInsurancePolicyManagerPolicyBenefitsRequest : WechatTenpayRequest
    {
        public static class Types
        {
            public class Benefit
            {
                /// <summary>
                /// 获取或设置权益标识。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("policy_benefit")]
                [System.Text.Json.Serialization.JsonPropertyName("policy_benefit")]
                public string? PolicyBenefit { get; set; }

                /// <summary>
                /// 获取或设置设置行为。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("action")]
                [System.Text.Json.Serialization.JsonPropertyName("action")]
                public string? Action { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置商户保单编号。
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string? OutInsuranceNumber { get; set; }

        /// <summary>
        /// 获取或设置保单权益列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("policy_benefit_list")]
        [System.Text.Json.Serialization.JsonPropertyName("policy_benefit_list")]
        public List<Types.Benefit>? PolicyBenefitList { get; set; }
    }
}
