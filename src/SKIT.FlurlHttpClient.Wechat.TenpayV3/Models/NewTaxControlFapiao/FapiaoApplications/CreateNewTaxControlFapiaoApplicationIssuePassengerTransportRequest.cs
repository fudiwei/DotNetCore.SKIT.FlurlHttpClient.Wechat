namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /new-tax-control-fapiao/fapiao-applications/issue-passenger-transport 接口的请求。</para>
    /// </summary>
    [WechatTenpaySensitive]
    public class CreateNewTaxControlFapiaoApplicationIssuePassengerTransportRequest : WechatTenpayRequest
    {
        public static class Types
        {
            public class Buyer : CreateNewTaxControlFapiaoApplicationIssueGeneralRequest.Types.Buyer
            {
            }

            public class FapiaoInfo : CreateNewTaxControlFapiaoApplicationIssueGeneralRequest.Types.__zz__FapiaoInfo
            {
                public static class Types
                {
                    public class Item : CreateNewTaxControlFapiaoApplicationIssueGeneralRequest.Types.FapiaoInfo.Types.Item
                    {
                        public static class Types
                        {
                            public class PassengerInformation
                            {
                                /// <summary>
                                /// 获取或设置出行人名称。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("name")]
                                [System.Text.Json.Serialization.JsonPropertyName("name")]
                                public string? Name { get; set; }

                                /// <summary>
                                /// 获取或设置证件类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("certificate_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("certificate_type")]
                                public string? CertificateType { get; set; }

                                /// <summary>
                                /// 获取或设置证件号码。
                                /// </summary>
                                /// <remarks>
                                /// 该属性是敏感数据字段，需要使用平台公钥或证书加密。
                                /// </remarks>
                                [Newtonsoft.Json.JsonProperty("certificate_number")]
                                [System.Text.Json.Serialization.JsonPropertyName("certificate_number")]
                                [WechatTenpaySensitiveProperty(scheme: Constants.SignSchemes.WECHATPAY2_RSA_2048_WITH_SHA256, algorithm: Constants.EncryptionAlgorithms.RSA_2048_ECB_PKCS8_OAEP_WITH_SHA1_AND_MGF1)]
                                [WechatTenpaySensitiveProperty(scheme: Constants.SignSchemes.WECHATPAY2_SM2_WITH_SM3, algorithm: Constants.EncryptionAlgorithms.SM2_C1C3C2_ASN1)]
                                public string? CertificateNumber { get; set; }

                                /// <summary>
                                /// 获取或设置出行时间。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("departure_date")]
                                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
                                [System.Text.Json.Serialization.JsonPropertyName("departure_date")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
                                public DateTimeOffset DepartureTime { get; set; }

                                /// <summary>
                                /// 获取或设置出发地。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("departure_place")]
                                [System.Text.Json.Serialization.JsonPropertyName("departure_place")]
                                public string? DeparturePlace { get; set; }

                                /// <summary>
                                /// 获取或设置目的地。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("destination")]
                                [System.Text.Json.Serialization.JsonPropertyName("destination")]
                                public string? Destination { get; set; }

                                /// <summary>
                                /// 获取或设置交通工具类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("transportation_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("transportation_type")]
                                public string? TransportationType { get; set; }

                                /// <summary>
                                /// 获取或设置交通工具等级。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("transportation_classes")]
                                [System.Text.Json.Serialization.JsonPropertyName("transportation_classes")]
                                public string? TransportationClass { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置出行人额外信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("passenger_information")]
                        [System.Text.Json.Serialization.JsonPropertyName("passenger_information")]
                        public Types.PassengerInformation? PassengerInformation { get; set; }
                    }

                    public class Transaction : CreateNewTaxControlFapiaoApplicationIssueGeneralRequest.Types.FapiaoInfo.Types.Transaction
                    {
                    }
                }

                /// <summary>
                /// 获取或设置发票行列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("items")]
                [System.Text.Json.Serialization.JsonPropertyName("items")]
                public List<Types.Item>? ItemList { get; set; }

                /// <summary>
                /// 获取或设置交易信息列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("transaction_information")]
                [System.Text.Json.Serialization.JsonPropertyName("transaction_information")]
                public List<Types.Transaction>? TransactionList { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置子商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sub_mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("sub_mchid")]
        public string? SubMerchantId { get; set; }

        /// <summary>
        /// 获取或设置发票申请单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("fapiao_apply_id")]
        [System.Text.Json.Serialization.JsonPropertyName("fapiao_apply_id")]
        public string? FapiaoApplyId { get; set; }

        /// <summary>
        /// 获取或设置购买方信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("buyer_information")]
        [System.Text.Json.Serialization.JsonPropertyName("buyer_information")]
        public Types.Buyer? Buyer { get; set; }

        /// <summary>
        /// 获取或设置电子发票信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("fapiao_information")]
        [System.Text.Json.Serialization.JsonPropertyName("fapiao_information")]
        public Types.FapiaoInfo? FapiaoInfo { get; set; }
    }
}
