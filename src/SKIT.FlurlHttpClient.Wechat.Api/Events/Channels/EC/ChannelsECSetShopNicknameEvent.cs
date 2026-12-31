namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.set_shop_nickname" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/storebasics_callback/set_shop_nickname.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECSetShopNicknameEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置小店 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        [System.Xml.Serialization.XmlElement("appid", IsNullable = true)]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置旧昵称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("old_nickname")]
        [System.Text.Json.Serialization.JsonPropertyName("old_nickname")]
        [System.Xml.Serialization.XmlElement("old_nickname")]
        public string? OldNickname { get; set; }

        /// <summary>
        /// 获取或设置新昵称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("new_nickname")]
        [System.Text.Json.Serialization.JsonPropertyName("new_nickname")]
        [System.Xml.Serialization.XmlElement("new_nickname")]
        public string? NewNickname { get; set; }
    }
}
