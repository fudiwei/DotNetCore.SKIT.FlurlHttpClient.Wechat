namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.channels_ec_change_status" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/storebasics_callback/channels_ec_basic_change_status.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECChangeStatusEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置小店 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        [System.Xml.Serialization.XmlElement("appid", IsNullable = true)]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置变更时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("change_timestamp")]
        [System.Text.Json.Serialization.JsonPropertyName("change_timestamp")]
        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
        [System.Xml.Serialization.XmlElement("change_timestamp")]
        public long ChangeTimestamp { get; set; }

        /// <summary>
        /// 获取或设置旧状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("old_status")]
        [System.Text.Json.Serialization.JsonPropertyName("old_status")]
        [System.Xml.Serialization.XmlElement("old_status")]
        public string? OldStatus { get; set; }

        /// <summary>
        /// 获取或设置新状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("new_status")]
        [System.Text.Json.Serialization.JsonPropertyName("new_status")]
        [System.Xml.Serialization.XmlElement("new_status")]
        public string? NewStatus { get; set; }
    }
}
