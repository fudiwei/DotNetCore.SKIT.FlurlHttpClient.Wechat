namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/sale/profile 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopSaleProfileResponse : WechatApiResponse
    {
        public static class Types
        {
            public class DataList
            {
                public static class Types
                {
                    public class DimensionValueItem
                    {
                        /// <summary>
                        /// 获取或设置维度取值。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("dim_value")]
                        [System.Text.Json.Serialization.JsonPropertyName("dim_value")]
                        public string? DimensionValue { get; set; }

                        /// <summary>
                        /// 获取或设置该取值的人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("user_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("user_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int UserCount { get; set; }

                        /// <summary>
                        /// 获取或设置该取值占比。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal Ratio { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置维度字段名。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("dim_key")]
                [System.Text.Json.Serialization.JsonPropertyName("dim_key")]
                public string? DimensionKey { get; set; }

                /// <summary>
                /// 获取或设置维度取值分布列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("dim_value_list")]
                [System.Text.Json.Serialization.JsonPropertyName("dim_value_list")]
                public List<Types.DimensionValueItem>? DimensionValueList { get; set; }
            }

            public class DataStatus : ChannelsECCompassShopTransactionAnalysisResponse.Types.DataStatus
            {
            }
        }

        /// <summary>
        /// 获取或设置人群维度字段名列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("field_list")]
        [System.Text.Json.Serialization.JsonPropertyName("field_list")]
        public List<string>? FieldList { get; set; }

        /// <summary>
        /// 获取或设置人群维度数据列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_list")]
        [System.Text.Json.Serialization.JsonPropertyName("data_list")]
        public List<Types.DataList>? DataList { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
