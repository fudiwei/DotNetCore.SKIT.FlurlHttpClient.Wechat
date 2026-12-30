namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /shop/ec/category/get_category_relation_detail 接口的请求。</para>
    /// </summary>
    public class ShopECCategoryGetBusinessCategoryRelationDetailRequest : WechatApiRequest, IInferable<ShopECCategoryGetBusinessCategoryRelationDetailRequest, ShopECCategoryGetBusinessCategoryRelationDetailResponse>
    {
        /// <summary>
        /// 获取或设置类目 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("category_id")]
        [System.Text.Json.Serialization.JsonPropertyName("category_id")]
        public long CategoryId { get; set; }
    }
}
