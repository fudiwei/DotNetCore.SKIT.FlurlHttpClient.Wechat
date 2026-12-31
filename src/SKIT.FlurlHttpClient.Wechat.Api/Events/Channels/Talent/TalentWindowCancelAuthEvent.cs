namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.talent_window_cancel_auth" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/leagueheadsupplier/callback/talent_window_cancel_auth_callback.html ]]>
    /// </para>
    /// </summary>
    public class TalentWindowCancelAuthEvent : WechatApiEvent
    {
        public static class Types
        {
            public class EventData
            {
                /// <summary>
                /// 获取或设置达人平台 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("talent_appid")]
                [System.Text.Json.Serialization.JsonPropertyName("talent_appid")]
                [System.Xml.Serialization.XmlElement("talent_appid")]
                public string? TalentAppId { get; set; }

                /// <summary>
                /// 获取或设置达人 OpenFinderId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("openfinderid")]
                [System.Text.Json.Serialization.JsonPropertyName("openfinderid")]
                [System.Xml.Serialization.XmlElement("openfinderid")]
                public string? OpenFinderId { get; set; }

                /// <summary>
                /// 获取或设置达人 OpenTalentId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("opentalentid")]
                [System.Text.Json.Serialization.JsonPropertyName("opentalentid")]
                [System.Xml.Serialization.XmlElement("opentalentid")]
                public string? OpenTalentId { get; set; }

                /// <summary>
                /// 获取或设置达人昵称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("nickname")]
                [System.Text.Json.Serialization.JsonPropertyName("nickname")]
                [System.Xml.Serialization.XmlElement("nickname")]
                public string? Nickname { get; set; }

                /// <summary>
                /// 获取或设置达人头像 URL。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("head_img_url")]
                [System.Text.Json.Serialization.JsonPropertyName("head_img_url")]
                [System.Xml.Serialization.XmlElement("head_img_url")]
                public string? HeadImageUrl { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置事件数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("talent_info")]
        [System.Text.Json.Serialization.JsonPropertyName("talent_info")]
        [System.Xml.Serialization.XmlElement("talent_info")]
        public Types.EventData? EventData { get; set; }
    }
}
