namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /inspolicymgr/policies/{out_insurance_no}/benefits/batch-set 接口的响应。</para>
    /// </summary>
    public class BatchSetInsurancePolicyManagerPolicyBenefitsResponse : WechatTenpayResponse
    {
        /// <summary>
        /// 获取或设置商户保单编号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_insurance_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_insurance_no")]
        public string? OutInsuranceNumber { get; set; }

        /// <summary>
        /// 获取或设置设置成功的权益列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("succeed_list")]
        [System.Text.Json.Serialization.JsonPropertyName("succeed_list")]
        public List<string>? SucceededList { get; set; }

        /// <summary>
        /// 获取或设置设置失败的权益列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("failed_list")]
        [System.Text.Json.Serialization.JsonPropertyName("failed_list")]
        public List<string>? FailedList { get; set; }
    }
}
