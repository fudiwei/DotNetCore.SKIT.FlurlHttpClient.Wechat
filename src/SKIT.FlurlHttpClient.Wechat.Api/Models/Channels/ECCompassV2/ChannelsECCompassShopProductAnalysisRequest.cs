namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/product/analysis 接口的请求。</para>
    /// </summary>
    public class ChannelsECCompassShopProductAnalysisRequest : WechatApiRequest, IInferable<ChannelsECCompassShopProductAnalysisRequest, ChannelsECCompassShopProductAnalysisResponse>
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
        /// 获取或设置拆分维度列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("dimensions")]
        [System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        public List<string>? DimensionList { get; set; }

        /// <summary>
        /// 获取或设置商品 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("product_id")]
        [System.Text.Json.Serialization.JsonPropertyName("product_id")]
        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString | System.Text.Json.Serialization.JsonNumberHandling.WriteAsString)]
        public long? ProductId { get; set; }

        /// <summary>
        /// 获取或设置分页起始位置。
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
