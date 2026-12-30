namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/getbizcatflowdetail 接口的响应。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryFlowDetailResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Flow : ShopECCategoryGetBusinessCategoryFlowListResponse.Types.__zz__Flow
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
                /// 获取或设置审核材料。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("audit_info")]
                [System.Text.Json.Serialization.JsonPropertyName("audit_info")]
                public Types.AuditInfo? AuditInfo { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置审核单信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("info")]
        [System.Text.Json.Serialization.JsonPropertyName("info")]
        public Types.Flow? Flow { get; set; }
    }
}
