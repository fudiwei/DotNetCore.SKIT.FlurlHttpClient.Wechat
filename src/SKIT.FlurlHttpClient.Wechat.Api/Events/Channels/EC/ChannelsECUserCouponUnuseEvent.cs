namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.channels_ec_user_coupon_unuse" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/coupon_callback/channels_ec_user_coupon_unuse.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECUserCouponUnuseEvent : WechatApiEvent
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
                /// 获取或设置订单 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("order_id")]
                [System.Text.Json.Serialization.JsonPropertyName("order_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("order_id")]
                public long OrderId { get; set; }

                /// <summary>
                /// 获取或设置返还时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("unuse_time")]
                [System.Text.Json.Serialization.JsonPropertyName("unuse_time")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("unuse_time")]
                public long UnuseTimestamp { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置事件数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("use_info")]
        [System.Text.Json.Serialization.JsonPropertyName("use_info")]
        [System.Xml.Serialization.XmlElement("use_info")]
        public Types.EventData? EventData { get; set; }
    }
}
