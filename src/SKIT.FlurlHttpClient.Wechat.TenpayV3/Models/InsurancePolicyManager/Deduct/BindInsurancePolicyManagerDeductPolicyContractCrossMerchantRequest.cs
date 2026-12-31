namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /inspolicymgr/deduct/policies/{out_insurance_no}/cross-merchant-bind-contract 接口的请求。</para>
    /// </summary>
    public class BindInsurancePolicyManagerDeductPolicyContractCrossMerchantRequest : BindInsurancePolicyManagerDeductPolicyContractRequest
    {
        /// <summary>
        /// 获取或设置上传方商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("operator_mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("operator_mchid")]
        public string? OperatorMerchantId { get; set; }
    }
}
