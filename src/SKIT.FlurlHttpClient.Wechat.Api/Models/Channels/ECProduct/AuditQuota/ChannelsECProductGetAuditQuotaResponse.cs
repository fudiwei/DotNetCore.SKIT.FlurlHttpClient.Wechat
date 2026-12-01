namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/product/getauditquota 接口的响应。</para>
    /// </summary>
    public class ChannelsECProductGetAuditQuotaResponse : WechatApiResponse
    {
        public static class Types
        {
            public class AuditQuota
            {
                /// <summary>
                /// 获取或设置是否已被限制。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("block_status")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("block_status")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsBlocked { get; set; }

                /// <summary>
                /// 获取或设置可用配额。
                /// </summary>
                [Obsolete("相关接口或字段于 2026-11-26 下线。")]
                [Newtonsoft.Json.JsonProperty("avail_quota")]
                [System.Text.Json.Serialization.JsonPropertyName("avail_quota")]
                public int AvailableQuota { get; set; }

                /// <summary>
                /// 获取或设置总配额。
                /// </summary>
                [Obsolete("相关接口或字段于 2026-11-26 下线。")]
                [Newtonsoft.Json.JsonProperty("total_quota")]
                [System.Text.Json.Serialization.JsonPropertyName("total_quota")]
                public int TotalQuota { get; set; }

                /// <summary>
                /// 获取或设置是否不限制提审。
                /// </summary>
                [Obsolete("相关接口或字段于 2026-11-26 下线。")]
                [Newtonsoft.Json.JsonProperty("unlimited_type")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("unlimited_type")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsUnlimitedAudit { get; set; }

                /// <summary>
                /// 获取或设置审核总配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("audit_total_quota")]
                [System.Text.Json.Serialization.JsonPropertyName("audit_total_quota")]
                public int AuditTotalQuota { get; set; }

                /// <summary>
                /// 获取或设置审核剩余配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("audit_total_remaining")]
                [System.Text.Json.Serialization.JsonPropertyName("audit_total_remaining")]
                public int AuditRemainingQuota { get; set; }

                /// <summary>
                /// 获取或设置当日能否发布新增商品。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("new_product_can_publish")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("new_product_can_publish")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsNewProductCanPublish { get; set; }

                /// <summary>
                /// 获取或设置当日能否发布存量商品。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("onsale_product_can_publish")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("onsale_product_can_publish")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsOnsaleProductCanPublish { get; set; }

                /// <summary>
                /// 获取或设置新增商品审核总配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("new_product_total_quota")]
                [System.Text.Json.Serialization.JsonPropertyName("new_product_total_quota")]
                public int NewProductTotalQuota { get; set; }

                /// <summary>
                /// 获取或设置新增商品审核剩余配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("new_product_remaining")]
                [System.Text.Json.Serialization.JsonPropertyName("new_product_remaining")]
                public int NewProductRemainingQuota { get; set; }

                /// <summary>
                /// 获取或设置当日新增商品审核剩余配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("new_product_quota_remaining")]
                [System.Text.Json.Serialization.JsonPropertyName("new_product_quota_remaining")]
                public int NewProductPublishRemainingQuota { get; set; }

                /// <summary>
                /// 获取或设置当日存量商品审核剩余配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("onsale_product_quota_remaining")]
                [System.Text.Json.Serialization.JsonPropertyName("onsale_product_quota_remaining")]
                public int OnsaleProductPublishRemainingQuota { get; set; }

                /// <summary>
                /// 获取或设置同一主体开设的店铺新增商品时提审限额是否生效。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("entity_policy_active")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("entity_policy_active")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsEntityPolicyActive { get; set; }

                /// <summary>
                /// 获取或设置同一主体开设的店铺在架商品数是否已达上限。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("entity_reached_limit")]
                [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.NumericBooleanConverter))]
                [System.Text.Json.Serialization.JsonPropertyName("entity_reached_limit")]
                [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.NumericBooleanConverter))]
                public bool IsEntityLimitReached { get; set; }

                /// <summary>
                /// 获取或设置同一主体开设的店铺新增商品时提审总配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("entity_pool_total_quota")]
                [System.Text.Json.Serialization.JsonPropertyName("entity_pool_total_quota")]
                public int EntityPoolTotalQuota { get; set; }

                /// <summary>
                /// 获取或设置同一主体开设的店铺新增商品时提审剩余配额。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("entity_pool_remaining")]
                [System.Text.Json.Serialization.JsonPropertyName("entity_pool_remaining")]
                public int EntityPoolRemainingQuota { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置审核限额信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("audit_quota")]
        [System.Text.Json.Serialization.JsonPropertyName("audit_quota")]
        public Types.AuditQuota? AuditQuota { get; set; }
    }
}
