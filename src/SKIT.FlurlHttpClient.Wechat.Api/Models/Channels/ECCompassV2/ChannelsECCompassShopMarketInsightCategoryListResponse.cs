namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/market/insight/category/list 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopMarketInsightCategoryListResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Category
            {
                /// <summary>
                /// 获取或设置类目 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("categoryId")]
                [System.Text.Json.Serialization.JsonPropertyName("categoryId")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                public long CategoryId { get; set; }

                /// <summary>
                /// 获取或设置类目名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("categoryName")]
                [System.Text.Json.Serialization.JsonPropertyName("categoryName")]
                public string? CategoryName { get; set; }

                /// <summary>
                /// 获取或设置下级类目列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sub")]
                [System.Text.Json.Serialization.JsonPropertyName("sub")]
                public List<Category>? SubCategoryList { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置当前店铺 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("biz_id")]
        [System.Text.Json.Serialization.JsonPropertyName("biz_id")]
        public string? BusinessId { get; set; }

        /// <summary>
        /// 获取或设置三级类目树。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("list")]
        [System.Text.Json.Serialization.JsonPropertyName("list")]
        public List<Types.Category>? CategoryList { get; set; }
    }
}
