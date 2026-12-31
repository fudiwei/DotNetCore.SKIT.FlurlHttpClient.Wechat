namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.qrcode_status" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/funds_callback/qrcode_status.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECQrcodeStatusEvent : WechatApiEvent
    {
        public static class Types
        {
            public class EventData
            {
                /// <summary>
                /// 获取或设置二维码 Ticket。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("ticket")]
                [System.Text.Json.Serialization.JsonPropertyName("ticket")]
                [System.Xml.Serialization.XmlElement("ticket")]
                public string? Ticket { get; set; }

                /// <summary>
                /// 获取或设置二维码状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置扫码者身份类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("scan_user_type")]
                [System.Text.Json.Serialization.JsonPropertyName("scan_user_type")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("scan_user_type")]
                public int ScanUserType { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置事件数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("qrcode_info")]
        [System.Text.Json.Serialization.JsonPropertyName("qrcode_info")]
        [System.Xml.Serialization.XmlElement("qrcode_info")]
        public Types.EventData? EventData { get; set; }
    }
}
