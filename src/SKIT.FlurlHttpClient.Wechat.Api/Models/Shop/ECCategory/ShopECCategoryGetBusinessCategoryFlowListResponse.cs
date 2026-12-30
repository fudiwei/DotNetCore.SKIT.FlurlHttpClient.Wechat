namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/getbizcatflowlist 接口的响应。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryFlowListResponse : WechatApiResponse
    {
        public static class Types
        {
            public abstract class __zz__Flow
            {
                /// <summary>
                /// 获取或设置审核单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("audit_id")]
                [System.Text.Json.Serialization.JsonPropertyName("audit_id")]
                public long AuditId { get; set; }

                /// <summary>
                /// 获取或设置类目 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("cat_id")]
                [System.Text.Json.Serialization.JsonPropertyName("cat_id")]
                public long CategoryId { get; set; }

                /// <summary>
                /// 获取或设置资质 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("qua_id")]
                [System.Text.Json.Serialization.JsonPropertyName("qua_id")]
                public long QualificationId { get; set; }

                /// <summary>
                /// 获取或设置审核单状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置驳回原因。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("audit_reason")]
                [System.Text.Json.Serialization.JsonPropertyName("audit_reason")]
                public string? AuditReason { get; set; }

                /// <summary>
                /// 获取或设置创建时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("create_time")]
                [System.Text.Json.Serialization.JsonPropertyName("create_time")]
                public long CreateTimestamp { get; set; }

                /// <summary>
                /// 获取或设置更新时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("update_time")]
                [System.Text.Json.Serialization.JsonPropertyName("update_time")]
                public long UpdateTimestamp { get; set; }

                /// <summary>
                /// 获取或设置审核时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("audit_time")]
                [System.Text.Json.Serialization.JsonPropertyName("audit_time")]
                public long AuditTimestamp { get; set; }
            }

            public class Flow : __zz__Flow
            {
                public static class Types
                {
                    public abstract class __zz__AuditInfo
                    {
                        /// <summary>
                        /// 获取或设置三级类目 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("level3")]
                        [System.Text.Json.Serialization.JsonPropertyName("level3")]
                        public long? ThirdCategoryId { get; set; }

                        /// <summary>
                        /// 获取或设置是否为新版证照组申请流程。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("is_new_apply_cat")]
                        [System.Text.Json.Serialization.JsonPropertyName("is_new_apply_cat")]
                        public bool IsNewApplyCategory { get; set; }

                        /// <summary>
                        /// 获取或设置资质资料文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("certificate")]
                        [System.Text.Json.Serialization.JsonPropertyName("certificate")]
                        public List<string>? CertificateFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置报备函文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("baobeihan")]
                        [System.Text.Json.Serialization.JsonPropertyName("baobeihan")]
                        public List<string>? BaobeihanFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置经营证明文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("jingyingzhengming")]
                        [System.Text.Json.Serialization.JsonPropertyName("jingyingzhengming")]
                        public List<string>? JingyingzhengmingFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置带货口碑文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("daihuokoubei")]
                        [System.Text.Json.Serialization.JsonPropertyName("daihuokoubei")]
                        public List<string>? DaihuokoubeiFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置入驻证明文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("ruzhuzhizhi")]
                        [System.Text.Json.Serialization.JsonPropertyName("ruzhuzhizhi")]
                        public List<string>? RuzhuzizhiFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置经营流水文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("jingyingliushui")]
                        [System.Text.Json.Serialization.JsonPropertyName("jingyingliushui")]
                        public List<string>? JingyingliushuiFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置补充材料文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("buchongcailiao")]
                        [System.Text.Json.Serialization.JsonPropertyName("buchongcailiao")]
                        public List<string>? BuchongcailiaoFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置承诺函文件 ID 列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("commitment_letter_list")]
                        [System.Text.Json.Serialization.JsonPropertyName("commitment_letter_list")]
                        public List<string>? CommitmentLetterFileIdList { get; set; }

                        /// <summary>
                        /// 获取或设置经营平台。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("jingyingpingtai")]
                        [System.Text.Json.Serialization.JsonPropertyName("jingyingpingtai")]
                        public string? Jingyingpingtai { get; set; }

                        /// <summary>
                        /// 获取或设置账号名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("zhanghaomingcheng")]
                        [System.Text.Json.Serialization.JsonPropertyName("zhanghaomingcheng")]
                        public string? Zhanghaomingcheng { get; set; }

                        /// <summary>
                        /// 获取或设置账号链接。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("account_link")]
                        [System.Text.Json.Serialization.JsonPropertyName("account_link")]
                        public string? AccountUrl { get; set; }
                    }

                    public class AuditInfo : __zz__AuditInfo
                    {
                        public static class Types
                        {
                            public class Brand
                            {
                                /// <summary>
                                /// 获取或设置品牌 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("brand_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("brand_id")]
                                public long BrandId { get; set; }
                            }

                            public abstract class __zz__LicenseGroup
                            {
                                /// <summary>
                                /// 获取或设置证照组 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("license_group_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("license_group_id")]
                                public long LicenseGroupId { get; set; }
                            }

                            public class LicenseGroup : __zz__LicenseGroup
                            {
                                public static class Types
                                {
                                    public abstract class __zz__License
                                    {
                                        /// <summary>
                                        /// 获取或设置证照 ID。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("license_id")]
                                        [System.Text.Json.Serialization.JsonPropertyName("license_id")]
                                        public long LicenseId { get; set; }

                                        /// <summary>
                                        /// 获取或设置证照材料文件 ID 列表。
                                        /// </summary>
                                        [Newtonsoft.Json.JsonProperty("file_id_list")]
                                        [System.Text.Json.Serialization.JsonPropertyName("file_id_list")]
                                        public List<string>? FileIdList { get; set; }
                                    }

                                    public class License : __zz__License
                                    {
                                        public static class Types
                                        {
                                            public class Field
                                            {
                                                /// <summary>
                                                /// 获取或设置字段键。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("key")]
                                                [System.Text.Json.Serialization.JsonPropertyName("key")]
                                                public string? Key { get; set; }

                                                /// <summary>
                                                /// 获取或设置字段值。
                                                /// </summary>
                                                [Newtonsoft.Json.JsonProperty("value")]
                                                [System.Text.Json.Serialization.JsonPropertyName("value")]
                                                public string? Value { get; set; }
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
        /// 获取或设置审核单列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Flow>? FlowList { get; set; }
    }
}
