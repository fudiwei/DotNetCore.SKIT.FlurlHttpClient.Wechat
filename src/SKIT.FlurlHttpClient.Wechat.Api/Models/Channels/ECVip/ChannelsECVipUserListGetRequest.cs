namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/vip/user/list/get 接口的请求。</para>
    /// </summary>
    public class ChannelsECVipUserListGetRequest : WechatApiRequest, IInferable<ChannelsECVipUserListGetRequest, ChannelsECVipUserListGetResponse>
    {
        /// <summary>
        /// 获取或设置分页页数。
        /// </summary>
        [Obsolete("相关接口或字段于 2026-12-11 下线。")]
        [Newtonsoft.Json.JsonProperty("page_num")]
        [System.Text.Json.Serialization.JsonPropertyName("page_num")]
        public int? Page { get; set; }

        /// <summary>
        /// 获取或设置分页每页数量。
        /// <para>默认值：10</para>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("page_size")]
        [System.Text.Json.Serialization.JsonPropertyName("page_size")]
        public int Limit { get; set; } = 10;

        /// <summary>
        /// 获取或设置翻页游标。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("last_id")]
        [System.Text.Json.Serialization.JsonPropertyName("last_id")]
        public long Cursor { get; set; }

        /// <summary>
        /// 获取或设置是否不需要返回总数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("no_need_total_num")]
        [System.Text.Json.Serialization.JsonPropertyName("no_need_total_num")]
        public bool? NoRequireTotalCount { get; set; }
    }
}
