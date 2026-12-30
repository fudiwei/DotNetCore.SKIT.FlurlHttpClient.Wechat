namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/sale/profile 接口的请求。</para>
    /// </summary>
    public class ChannelsECCompassShopSaleProfileRequest : WechatApiRequest, IInferable<ChannelsECCompassShopSaleProfileRequest, ChannelsECCompassShopSaleProfileResponse>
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
        /// 获取或设置人群类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("user_type")]
        [System.Text.Json.Serialization.JsonPropertyName("user_type")]
        public string? UserType { get; set; }

        /// <summary>
        /// 获取或设置人群维度字段名列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("field_list")]
        [System.Text.Json.Serialization.JsonPropertyName("field_list")]
        public List<string>? FieldList { get; set; }
    }
}
