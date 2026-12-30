namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/getbizcatflowlist 接口的请求。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryFlowListRequest : WechatApiRequest, IInferable<ShopECCategoryGetBusinessCategoryFlowListRequest, ShopECCategoryGetBusinessCategoryFlowListResponse>
    {
        /// <summary>
        /// 获取或设置是否过滤状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("is_filter_status")]
        [System.Text.Json.Serialization.JsonPropertyName("is_filter_status")]
        public bool IsFilterStatus { get; set; }

        /// <summary>
        /// 获取或设置过滤的审核单状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("status")]
        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public int? Status { get; set; }

        /// <summary>
        /// 获取或设置分页起始位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("offset")]
        [System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int Offset { get; set; }

        /// <summary>
        /// 获取或设置分页每页数量。
        /// <para>默认值：10</para>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limit")]
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int Limit { get; set; } = 10;
    }
}
