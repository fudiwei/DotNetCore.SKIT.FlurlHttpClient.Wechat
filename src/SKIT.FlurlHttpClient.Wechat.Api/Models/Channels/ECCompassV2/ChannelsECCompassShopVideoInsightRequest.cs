namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/video/insight 接口的请求。</para>
    /// </summary>
    public class ChannelsECCompassShopVideoInsightRequest : WechatApiRequest, IInferable<ChannelsECCompassShopVideoInsightRequest, ChannelsECCompassShopVideoInsightResponse>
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
        public List<long>? CategoryIdList { get; set; }

        /// <summary>
        /// 获取或设置交易来源类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sale_type")]
        [System.Text.Json.Serialization.JsonPropertyName("sale_type")]
        public int SaleType { get; set; }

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
