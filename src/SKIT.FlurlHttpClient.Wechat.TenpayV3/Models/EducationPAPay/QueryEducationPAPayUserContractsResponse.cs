namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [GET] /edu-papay/user/{openid}/contracts 接口的响应。</para>
    /// </summary>
    public class QueryEducationPAPayUserContractsResponse : WechatTenpayResponse
    {
        public static class Types
        {
            public class UserContract
            {
                public static class Types
                {
                    public class Contract
                    {
                        /// <summary>
                        /// 获取或设置签约协议号。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("contract_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("contract_id")]
                        public string? ContractId { get; set; }

                        /// <summary>
                        /// 获取或设置签约状态。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("contract_status")]
                        [System.Text.Json.Serialization.JsonPropertyName("contract_status")]
                        public string? Status { get; set; }

                        /// <summary>
                        /// 获取或设置签约时间。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("create_time")]
                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
                        [System.Text.Json.Serialization.JsonPropertyName("create_time")]
                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
                        public DateTimeOffset CreateTime { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置微信商户号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sp_mchid")]
                [System.Text.Json.Serialization.JsonPropertyName("sp_mchid")]
                public string? MerchantId { get; set; }

                /// <summary>
                /// 获取或设置子商户号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sub_mchid")]
                [System.Text.Json.Serialization.JsonPropertyName("sub_mchid")]
                public string? SubMerchantId { get; set; }

                /// <summary>
                /// 获取或设置微信 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("appid")]
                [System.Text.Json.Serialization.JsonPropertyName("appid")]
                public string? AppId { get; set; }

                /// <summary>
                /// 获取或设置子商户微信 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sub_appid")]
                [System.Text.Json.Serialization.JsonPropertyName("sub_appid")]
                public string? SubAppId { get; set; }

                /// <summary>
                /// 获取或设置委托代扣模板 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("plan_id")]
                [System.Text.Json.Serialization.JsonPropertyName("plan_id")]
                public string? PlanId { get; set; }

                /// <summary>
                /// 获取或设置用户 OpenId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("openid")]
                [System.Text.Json.Serialization.JsonPropertyName("openid")]
                public string? OpenId { get; set; }

                /// <summary>
                /// 获取或设置子商户用户 OpenId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sub_openid")]
                [System.Text.Json.Serialization.JsonPropertyName("sub_openid")]
                public string? SubOpenId { get; set; }

                /// <summary>
                /// 获取或设置签约信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("contract_information")]
                [System.Text.Json.Serialization.JsonPropertyName("contract_information")]
                public Types.Contract? Contract { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置签约列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data")]
        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public List<Types.UserContract>? UserContractList { get; set; }

        /// <summary>
        /// 获取或设置分页起始位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("offset")]
        [System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int Offset { get; set; }

        /// <summary>
        /// 获取或设置分页大小。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limit")]
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int Limit { get; set; }

        /// <summary>
        /// 获取或设置数据总条数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("total_count")]
        [System.Text.Json.Serialization.JsonPropertyName("total_count")]
        public int TotalCount { get; set; }
    }
}
