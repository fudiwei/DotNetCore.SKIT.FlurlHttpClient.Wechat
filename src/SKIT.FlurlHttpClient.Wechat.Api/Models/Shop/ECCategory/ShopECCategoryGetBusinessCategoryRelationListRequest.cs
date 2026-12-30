namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/get_category_relation_list 接口的请求。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryRelationListRequest : WechatApiRequest, IInferable<ShopECCategoryGetBusinessCategoryRelationListRequest, ShopECCategoryGetBusinessCategoryRelationListResponse>
    {
        /// <summary>
        /// 获取或设置是否过滤状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("is_filter_status")]
        [System.Text.Json.Serialization.JsonPropertyName("is_filter_status")]
        public bool IsFilterStatus { get; set; }

        /// <summary>
        /// 获取或设置过滤的类目状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("status")]
        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public int? Status { get; set; }
    }
}
