namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /wxa/sec/queryblocktmplmsg 接口的请求。</para>
    /// </summary>
    public class WxaSecQueryBlockTemplateMessageRequest : WechatApiRequest, IInferable<WxaSecQueryBlockTemplateMessageRequest, WxaSecQueryBlockTemplateMessageResponse>
    {
        /// <summary>
        /// 获取或设置被拦截的模板消息 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("tmpl_msg_id")]
        [System.Text.Json.Serialization.JsonPropertyName("tmpl_msg_id")]
        public string? TemplateMessageId { get; set; }

        /// <summary>
        /// 获取或设置分页游标。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("largest_id")]
        [System.Text.Json.Serialization.JsonPropertyName("largest_id")]
        public long Cursor { get; set; }

        /// <summary>
        /// 获取或设置分页每页数量。
        /// <para>默认值：100</para>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limit")]
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int Limit { get; set; } = 100;
    }
}
