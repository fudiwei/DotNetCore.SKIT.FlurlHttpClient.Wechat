namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.channels_ec_close_store" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/storebasics_callback/channels_ec_basic_close_store.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECCloseStoreEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置小店 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        [System.Xml.Serialization.XmlElement("appid", IsNullable = true)]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置注销时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("close_timestamp")]
        [System.Text.Json.Serialization.JsonPropertyName("close_timestamp")]
        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
        [System.Xml.Serialization.XmlElement("close_timestamp")]
        public long CloseTimestamp { get; set; }
    }
}
