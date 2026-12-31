namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.channels_ec_coupon_receive" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/coupon_callback/channels_ec_coupon_receive.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECCouponReceiveEvent : WechatApiEvent
    {
        public static class Types
        {
            public class EventData
            {
                /// <summary>
                /// 获取或设置用户优惠券 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("user_coupon_id")]
                [System.Text.Json.Serialization.JsonPropertyName("user_coupon_id")]
                [System.Xml.Serialization.XmlElement("user_coupon_id")]
                public string? UserCouponId { get; set; }

                /// <summary>
                /// 获取或设置优惠券 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("coupon_id")]
                [System.Text.Json.Serialization.JsonPropertyName("coupon_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("coupon_id")]
                public long CouponId { get; set; }

                /// <summary>
                /// 获取或设置领券时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("receive_time")]
                [System.Text.Json.Serialization.JsonPropertyName("receive_time")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("receive_time")]
                public long ReceiveTimestamp { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置事件数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("receive_info")]
        [System.Text.Json.Serialization.JsonPropertyName("receive_info")]
        [System.Xml.Serialization.XmlElement("receive_info")]
        public Types.EventData? EventData { get; set; }

        [Obsolete("请使用 `EventData` 属性替代。", error: true)]
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        [System.Xml.Serialization.XmlIgnore]
        public Types.EventData? UserCoupon
        {
            get { return EventData; }
            set { EventData = value; }
        }
    }
}
