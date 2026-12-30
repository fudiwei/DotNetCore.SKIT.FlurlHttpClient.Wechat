namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/get_category_relation_detail 接口的响应。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryRelationDetailResponse : WechatApiResponse
    {
        public static class Types
        {
            public class AuditInfo : ShopECCategoryGetBusinessCategoryFlowListResponse.Types.Flow.Types.__zz__AuditInfo
            {
                public static class Types
                {
                    public class Brand : ShopECCategoryGetBusinessCategoryFlowListResponse.Types.Flow.Types.AuditInfo.Types.Brand
                    {
                    }

                    public class LicenseGroup : ShopECCategoryGetBusinessCategoryFlowListResponse.Types.Flow.Types.AuditInfo.Types.__zz__LicenseGroup
                    {
                        public static class Types
                        {
                            public class License : ShopECCategoryGetBusinessCategoryFlowListResponse.Types.Flow.Types.AuditInfo.Types.LicenseGroup.Types.__zz__License
                            {
                                public static class Types
                                {
                                    public class Field : ShopECCategoryGetBusinessCategoryFlowListResponse.Types.Flow.Types.AuditInfo.Types.LicenseGroup.Types.License.Types.Field
                                    {
                                    }
                                }

                                /// <summary>
                                /// 获取或设置证照字段列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("license_field_list")]
                                [System.Text.Json.Serialization.JsonPropertyName("license_field_list")]
                                public List<Types.Field>? FieldList { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置证照信息。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("license")]
                        [System.Text.Json.Serialization.JsonPropertyName("license")]
                        public Types.License? License { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置证照组列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("license_group_list")]
                [System.Text.Json.Serialization.JsonPropertyName("license_group_list")]
                public List<Types.LicenseGroup>? LicenseGroupList { get; set; }

                /// <summary>
                /// 获取或设置品牌列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("brand_list")]
                [System.Text.Json.Serialization.JsonPropertyName("brand_list")]
                public List<Types.Brand>? BrandList { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置类目 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("category_id")]
        [System.Text.Json.Serialization.JsonPropertyName("category_id")]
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
        /// 获取或设置审核材料。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("audit_info")]
        [System.Text.Json.Serialization.JsonPropertyName("audit_info")]
        public Types.AuditInfo? AuditInfo { get; set; }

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
