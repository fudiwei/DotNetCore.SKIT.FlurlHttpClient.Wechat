namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.channels_ec_coupon_info_change" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/coupon_callback/channels_ec_coupon_info_change.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECCouponInfoChangeEvent : WechatApiEvent
    {
        public static class Types
        {
            public class EventData
            {
                /// <summary>
                /// 获取或设置优惠券 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("coupon_id")]
                [System.Text.Json.Serialization.JsonPropertyName("coupon_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("coupon_id")]
                public long CouponId { get; set; }

                /// <summary>
                /// 获取或设置变更时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("change_time")]
                [System.Text.Json.Serialization.JsonPropertyName("change_time")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("change_time")]
                public long ChangeTimestamp { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置事件数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("coupon_info")]
        [System.Text.Json.Serialization.JsonPropertyName("coupon_info")]
        [System.Xml.Serialization.XmlElement("coupon_info")]
        public Types.EventData? EventData { get; set; }
    }
}
