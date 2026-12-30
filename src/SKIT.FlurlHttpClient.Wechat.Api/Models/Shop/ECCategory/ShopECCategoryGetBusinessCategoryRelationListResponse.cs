namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/get_category_relation_list 接口的响应。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryRelationListResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Relation
            {
                /// <summary>
                /// 获取或设置类目 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("id")]
                [System.Text.Json.Serialization.JsonPropertyName("id")]
                public long CategoryId { get; set; }

                /// <summary>
                /// 获取或设置资质 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("qua_id")]
                [System.Text.Json.Serialization.JsonPropertyName("qua_id")]
                public long QualificationId { get; set; }

                /// <summary>
                /// 获取或设置类目状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置失效原因。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("uneffective_reason")]
                [System.Text.Json.Serialization.JsonPropertyName("uneffective_reason")]
                public string? UneffectiveReason { get; set; }

                /// <summary>
                /// 获取或设置生效时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("effective_time")]
                [System.Text.Json.Serialization.JsonPropertyName("effective_time")]
                public long EffectiveTimestamp { get; set; }

                /// <summary>
                /// 获取或设置失效时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("uneffective_time")]
                [System.Text.Json.Serialization.JsonPropertyName("uneffective_time")]
                public long UneffectiveTimestamp { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置类目权限列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Relation>? RelationList { get; set; }
    }
}
