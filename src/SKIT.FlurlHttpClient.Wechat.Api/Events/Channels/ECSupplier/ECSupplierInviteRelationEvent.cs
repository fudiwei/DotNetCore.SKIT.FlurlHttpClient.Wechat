namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.ec_supplier_invite_relation" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/supplier/notify/partnership/invite_supplier.html ]]>
    /// </para>
    /// </summary>
    public class ECSupplierInviteRelationEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置商家小店 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        [System.Xml.Serialization.XmlElement("appid")]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置邀请时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invite_time")]
        [System.Text.Json.Serialization.JsonPropertyName("invite_time")]
        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
        [System.Xml.Serialization.XmlElement("invite_time")]
        public long InviteTimestamp { get; set; }
    }
}
