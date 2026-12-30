namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /wxa/sec/queryblocktmplmsg 接口的响应。</para>
    /// </summary>
    public class WxaSecQueryBlockTemplateMessageResponse : WechatApiResponse
    {
        public static class Types
        {
            public class TemplateMessageInfo
            {
                /// <summary>
                /// 获取或设置下一页分页游标。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("id")]
                [System.Text.Json.Serialization.JsonPropertyName("id")]
                public long NextCursor { get; set; }

                /// <summary>
                /// 获取或设置模板消息 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("tmpl_msg_id")]
                [System.Text.Json.Serialization.JsonPropertyName("tmpl_msg_id")]
                public string? TemplateMessageId { get; set; }

                /// <summary>
                /// 获取或设置模板消息标题。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("title")]
                [System.Text.Json.Serialization.JsonPropertyName("title")]
                public string? Title { get; set; }

                /// <summary>
                /// 获取或设置模板消息内容。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("content")]
                [System.Text.Json.Serialization.JsonPropertyName("content")]
                public string? Content { get; set; }

                /// <summary>
                /// 获取或设置下发时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("send_timestamp")]
                [System.Text.Json.Serialization.JsonPropertyName("send_timestamp")]
                public long SendTimestamp { get; set; }

                /// <summary>
                /// 获取或设置下发用户 OpenId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("openid")]
                [System.Text.Json.Serialization.JsonPropertyName("openid")]
                public string? OpenId { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置模板消息信息列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("msginfo")]
        [System.Text.Json.Serialization.JsonPropertyName("msginfo")]
        public List<Types.TemplateMessageInfo>? TemplateMessageInfoList { get; set; }
    }
}
