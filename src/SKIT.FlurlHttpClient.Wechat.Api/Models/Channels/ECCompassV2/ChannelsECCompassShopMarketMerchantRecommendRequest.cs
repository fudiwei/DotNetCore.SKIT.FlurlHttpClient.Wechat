namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/market/merchant/recommend 接口的请求。</para>
    /// </summary>
    public class ChannelsECCompassShopMarketMerchantRecommendRequest : WechatApiRequest, IInferable<ChannelsECCompassShopMarketMerchantRecommendRequest, ChannelsECCompassShopMarketMerchantRecommendResponse>
    {
        /// <summary>
        /// 获取或设置区间开始日期字符串（格式：yyyyMMdd）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("begin_date")]
        [System.Text.Json.Serialization.JsonPropertyName("begin_date")]
        public string? BeginDateString { get; set; }

        /// <summary>
        /// 获取或设置区间结束日期字符串（格式：yyyyMMdd）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("end_date")]
        [System.Text.Json.Serialization.JsonPropertyName("end_date")]
        public string? EndDateString { get; set; }

        /// <summary>
        /// 获取或设置类目 ID 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("cat_id")]
        [System.Text.Json.Serialization.JsonPropertyName("cat_id")]
        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
        public List<long>? CategoryIdList { get; set; }

        /// <summary>
        /// 获取或设置榜单类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("rank_type")]
        [System.Text.Json.Serialization.JsonPropertyName("rank_type")]
        public int RankType { get; set; }

        /// <summary>
        /// 获取或设置分页偏移起始位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("offset")]
        [System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int? Offset { get; set; }

        /// <summary>
        /// 获取或设置分页每页数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limit")]
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }
    }
}
