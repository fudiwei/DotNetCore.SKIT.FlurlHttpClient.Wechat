namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.api_diff" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/common_callback/API_change_log_callback.html ]]> <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/talent/notify/API_change_log_callback.html ]]> <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/leagueheadsupplier/callback/API_change_log_callback.html ]]> <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/supplier/notify/common_callback/API_change_log_callback.html ]]>
    /// </para>
    /// </summary>
    public class APIDiffEvent : WechatApiEvent
    {
        public static class Types
        {
            public class APIChange
            {
                /// <summary>
                /// 获取或设置中文名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("chinese_name")]
                [System.Text.Json.Serialization.JsonPropertyName("chinese_name")]
                [System.Xml.Serialization.XmlElement("chinese_name")]
                public string? ChineseName { get; set; }

                /// <summary>
                /// 获取或设置接口路径。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("cgi_path")]
                [System.Text.Json.Serialization.JsonPropertyName("cgi_path")]
                [System.Xml.Serialization.XmlElement("cgi_path")]
                public string? CgiPath { get; set; }

                /// <summary>
                /// 获取或设置文档 URL。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("doc_url")]
                [System.Text.Json.Serialization.JsonPropertyName("doc_url")]
                [System.Xml.Serialization.XmlElement("doc_url")]
                public string? DocumentationUrl { get; set; }

                /// <summary>
                /// 获取或设置内容描述。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("change_content")]
                [System.Text.Json.Serialization.JsonPropertyName("change_content")]
                [System.Xml.Serialization.XmlElement("change_content")]
                public string? ChangeContent { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置 API 变更详情列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("api_changes")]
        [System.Text.Json.Serialization.JsonPropertyName("api_changes")]
        [System.Xml.Serialization.XmlElement("api_changes", Type = typeof(Types.APIChange))]
        public List<Types.APIChange>? APIChangeList { get; set; }

        /// <summary>
        /// 获取或设置 API 变更日志文档 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("changelog_url")]
        [System.Text.Json.Serialization.JsonPropertyName("changelog_url")]
        [System.Xml.Serialization.XmlElement("changelog_url")]
        public string? ChangelogUrl { get; set; }

        /// <summary>
        /// 获取或设置 API 变更发生时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("change_time")]
        [System.Text.Json.Serialization.JsonPropertyName("change_time")]
        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
        [System.Xml.Serialization.XmlElement("change_time")]
        public long ChangeTimestamp { get; set; }
    }
}
