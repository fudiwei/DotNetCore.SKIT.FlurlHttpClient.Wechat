namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.channels_ec_withdraw_notify" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/funds_callback/channels_ec_withdraw_notify.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECWithdrawNotifyEvent : WechatApiEvent
    {
        public static class Types
        {
            public class EventData
            {
                /// <summary>
                /// 获取或设置提现单号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("withdraw_id")]
                [System.Text.Json.Serialization.JsonPropertyName("withdraw_id")]
                [System.Xml.Serialization.XmlElement("withdraw_id")]
                public string? WithdrawId { get; set; }

                /// <summary>
                /// 获取或设置事件类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("event")]
                [System.Text.Json.Serialization.JsonPropertyName("event")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("event")]
                public int EventType { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置事件数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("withdraw_info")]
        [System.Text.Json.Serialization.JsonPropertyName("withdraw_info")]
        [System.Xml.Serialization.XmlElement("withdraw_info")]
        public Types.EventData? EventData { get; set; }
    }
}
