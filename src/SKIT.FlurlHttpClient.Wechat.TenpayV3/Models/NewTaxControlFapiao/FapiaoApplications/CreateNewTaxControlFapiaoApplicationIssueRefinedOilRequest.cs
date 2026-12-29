namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /new-tax-control-fapiao/fapiao-applications/issue-refined-oil 接口的请求。</para>
    /// </summary>
    [WechatTenpaySensitive]
    public class CreateNewTaxControlFapiaoApplicationIssueRefinedOilRequest : WechatTenpayRequest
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
                            public class RefinedOilInformation
                            {
                                /// <summary>
                                /// 获取或设置成品油站点。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("station")]
                                [System.Text.Json.Serialization.JsonPropertyName("station")]
                                public string? Station { get; set; }

                                /// <summary>
                                /// 获取或设置交易时间。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("trade_time")]
                                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
                                [System.Text.Json.Serialization.JsonPropertyName("trade_time")]
                                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
                                public DateTimeOffset TradeTime { get; set; }

                                /// <summary>
                                /// 获取或设置加油枪号码。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("gun_number")]
                                [System.Text.Json.Serialization.JsonPropertyName("gun_number")]
                                public string? GunNumber { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置成品油行业额外信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refined_oil_information")]
                        [System.Text.Json.Serialization.JsonPropertyName("refined_oil_information")]
                        public Types.RefinedOilInformation? RefinedOilInformation { get; set; }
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
