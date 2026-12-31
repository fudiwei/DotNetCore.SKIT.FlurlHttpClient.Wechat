namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [GET] /inspolicymgr/user-pay/authorizations/{out_insurance_no} 接口的请求。</para>
    /// </summary>
    public class GetInsurancePolicyManagerUserPayAuthorizationByOutInsuranceNumberRequest : WechatTenpayRequest
    {
        /// <summary>
        /// 获取或设置商户保单编号。
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string? OutInsuranceNumber { get; set; }
    }
}
