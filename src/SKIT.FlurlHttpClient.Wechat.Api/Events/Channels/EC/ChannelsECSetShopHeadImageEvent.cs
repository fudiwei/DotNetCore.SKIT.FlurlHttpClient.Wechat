namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.set_shop_headimg" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/storebasics_callback/set_headimg.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECSetShopHeadImageEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置小店 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        [System.Xml.Serialization.XmlElement("appid", IsNullable = true)]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置旧头像 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("old_head_img_url")]
        [System.Text.Json.Serialization.JsonPropertyName("old_head_img_url")]
        [System.Xml.Serialization.XmlElement("old_head_img_url")]
        public string? OldHeadImageUrl { get; set; }

        /// <summary>
        /// 获取或设置新头像 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("new_head_img_url")]
        [System.Text.Json.Serialization.JsonPropertyName("new_head_img_url")]
        [System.Xml.Serialization.XmlElement("new_head_img_url")]
        public string? NewHeadImageUrl { get; set; }
    }
}
