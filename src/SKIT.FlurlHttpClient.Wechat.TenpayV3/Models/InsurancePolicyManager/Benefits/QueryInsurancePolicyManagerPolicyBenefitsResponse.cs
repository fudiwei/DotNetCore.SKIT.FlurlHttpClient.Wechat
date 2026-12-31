namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [GET] /inspolicymgr/policies/{out_insurance_no}/benefits 接口的响应。</para>
    /// </summary>
    public class QueryInsurancePolicyManagerPolicyBenefitsResponse : WechatTenpayResponse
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
        [Newtonsoft.Json.JsonProperty("out_insurance_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_insurance_no")]
        public string? OutInsuranceNumber { get; set; }

        /// <summary>
        /// 获取或设置保单权益列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data")]
        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public List<Types.Benefit>? PolicyBenefitList { get; set; }

        /// <summary>
        /// 获取或设置分页起始位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("offset")]
        [System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int Offset { get; set; }

        /// <summary>
        /// 获取或设置分页每页数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limit")]
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int Limit { get; set; }
    }
}
