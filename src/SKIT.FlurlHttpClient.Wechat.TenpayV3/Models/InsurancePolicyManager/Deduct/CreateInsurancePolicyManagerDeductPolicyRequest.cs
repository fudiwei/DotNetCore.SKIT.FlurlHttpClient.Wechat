namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /inspolicymgr/deduct/policies 接口的请求。</para>
    /// </summary>
    [WechatTenpaySensitive]
    public class CreateInsurancePolicyManagerDeductPolicyRequest : WechatTenpayRequest
    {
        /// <summary>
        /// 获取或设置微信 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("openid")]
        [System.Text.Json.Serialization.JsonPropertyName("openid")]
        public string? OpenId { get; set; }

        /// <summary>
        /// 获取或设置商户保单编号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_insurance_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_insurance_no")]
        public string? OutInsuranceNumber { get; set; }

        /// <summary>
        /// 获取或设置被保险人姓名列表。
        /// </summary>
        /// <remarks>
        /// 该属性是敏感数据字段，需要使用平台公钥或证书加密。
        /// </remarks>
        [Newtonsoft.Json.JsonProperty("insured_name_list")]
        [System.Text.Json.Serialization.JsonPropertyName("insured_name_list")]
        [WechatTenpaySensitiveProperty(scheme: Constants.SignSchemes.WECHATPAY2_RSA_2048_WITH_SHA256, algorithm: Constants.EncryptionAlgorithms.RSA_2048_ECB_PKCS8_OAEP_WITH_SHA1_AND_MGF1)]
        [WechatTenpaySensitiveProperty(scheme: Constants.SignSchemes.WECHATPAY2_SM2_WITH_SM3, algorithm: Constants.EncryptionAlgorithms.SM2_C1C3C2_ASN1)]
        public List<string>? InsuredNameList { get; set; }

        /// <summary>
        /// 获取或设置承保公司代码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("insurance_company_code")]
        [System.Text.Json.Serialization.JsonPropertyName("insurance_company_code")]
        public string? InsuranceCompanyCode { get; set; }

        /// <summary>
        /// 获取或设置保单生效时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("effective_time")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("effective_time")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
        public DateTimeOffset? EffectiveTime { get; set; }

        /// <summary>
        /// 获取或设置保单失效时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("expired_time")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("expired_time")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
        public DateTimeOffset? ExpiredTime { get; set; }

        /// <summary>
        /// 获取或设置保障详情。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("coverage_detail")]
        [System.Text.Json.Serialization.JsonPropertyName("coverage_detail")]
        public string? CoverageDetail { get; set; }

        /// <summary>
        /// 获取或设置是否支持续保。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("support_renewal")]
        [System.Text.Json.Serialization.JsonPropertyName("support_renewal")]
        public bool IsSupportRenewal { get; set; }

        /// <summary>
        /// 获取或设置可续保开始时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("start_renewal_time")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("start_renewal_time")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
        public DateTimeOffset? StartRenewalTime { get; set; }

        /// <summary>
        /// 获取或设置可续保结束时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("end_renewal_time")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("end_renewal_time")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
        public DateTimeOffset? EndRenewalTime { get; set; }

        /// <summary>
        /// 获取或设置保单类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("policy_type")]
        [System.Text.Json.Serialization.JsonPropertyName("policy_type")]
        public string? PolicyType { get; set; }

        /// <summary>
        /// 获取或设置车牌信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("car_number")]
        [System.Text.Json.Serialization.JsonPropertyName("car_number")]
        public string? CarNumber { get; set; }

        /// <summary>
        /// 获取或设置宠物名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("pet_name")]
        [System.Text.Json.Serialization.JsonPropertyName("pet_name")]
        public string? PetName { get; set; }

        /// <summary>
        /// 获取或设置地址信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("address")]
        [System.Text.Json.Serialization.JsonPropertyName("address")]
        public string? Address { get; set; }

        /// <summary>
        /// 获取或设置保单状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("policy_state")]
        [System.Text.Json.Serialization.JsonPropertyName("policy_state")]
        public string? PolicyState { get; set; }

        /// <summary>
        /// 获取或设置保险公司保单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("policy_code")]
        [System.Text.Json.Serialization.JsonPropertyName("policy_code")]
        public string? PolicyCode { get; set; }

        /// <summary>
        /// 获取或设置保单扣费周期列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("policy_periods")]
        [System.Text.Json.Serialization.JsonPropertyName("policy_periods")]
        public List<int>? PolicyPeriodList { get; set; }

        /// <summary>
        /// 获取或设置是否为赠险。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("free_insurance")]
        [System.Text.Json.Serialization.JsonPropertyName("free_insurance")]
        public bool IsFreeInsurance { get; set; }

        /// <summary>
        /// 获取或设置是否与其它保单合并扣费。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("combined_payment")]
        [System.Text.Json.Serialization.JsonPropertyName("combined_payment")]
        public bool? IsCombinedPayment { get; set; }

        /// <summary>
        /// 获取或设置缴费方式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payment_method")]
        [System.Text.Json.Serialization.JsonPropertyName("payment_method")]
        public string? PaymentMethod { get; set; }

        /// <summary>
        /// 获取或设置期交保费模式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("period_premium_mode")]
        [System.Text.Json.Serialization.JsonPropertyName("period_premium_mode")]
        public string? PeriodPremiumMode { get; set; }

        /// <summary>
        /// 获取或设置缴费周期类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payment_period")]
        [System.Text.Json.Serialization.JsonPropertyName("payment_period")]
        public string? PaymentPeriodType { get; set; }

        /// <summary>
        /// 获取或设置首期保费金额（单位：分）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("first_period_amount")]
        [System.Text.Json.Serialization.JsonPropertyName("first_period_amount")]
        public int? FirstPeriodAmount { get; set; }

        /// <summary>
        /// 获取或设置后续每期保费金额（单位：分）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("subsequent_period_amount")]
        [System.Text.Json.Serialization.JsonPropertyName("subsequent_period_amount")]
        public int? SubsequentPeriodAmount { get; set; }

        /// <summary>
        /// 获取或设置保障期限类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("coverage_term_type")]
        [System.Text.Json.Serialization.JsonPropertyName("coverage_term_type")]
        public string? CoverageTermType { get; set; }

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
        /// 获取或设置委托代扣模板 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("plan_id")]
        [System.Text.Json.Serialization.JsonPropertyName("plan_id")]
        public string? PlanId { get; set; }

        /// <summary>
        /// 获取或设置商户签约协议号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_contract_code")]
        [System.Text.Json.Serialization.JsonPropertyName("out_contract_code")]
        public string? OutContractCode { get; set; }
    }
}
