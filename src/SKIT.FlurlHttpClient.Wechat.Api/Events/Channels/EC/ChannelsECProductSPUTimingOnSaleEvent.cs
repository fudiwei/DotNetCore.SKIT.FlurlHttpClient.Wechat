namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.product_spu_timing_onsale" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/shop/notify/product_callback/Product_TimingOnSale_Event_Notification.html ]]>
    /// </para>
    /// </summary>
    public class ChannelsECProductSPUTimingOnSaleEvent : WechatApiEvent
    {
        public static class Types
        {
            public class Product
            {
                /// <summary>
                /// 获取或设置商品 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_id")]
                [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("product_id")]
                public long ProductId { get; set; }

                /// <summary>
                /// 获取或设置操作类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("oper_type")]
                [System.Text.Json.Serialization.JsonPropertyName("oper_type")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("oper_type")]
                public int OperateType { get; set; }

                /// <summary>
                /// 获取或设置开售时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("onsale_time")]
                [System.Text.Json.Serialization.JsonPropertyName("onsale_time")]
                [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                [System.Xml.Serialization.XmlElement("onsale_time")]
                public long OnSaleTimestamp { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置商品信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductSpuTimingOnSale")]
        [System.Text.Json.Serialization.JsonPropertyName("ProductSpuTimingOnSale")]
        [System.Xml.Serialization.XmlElement("ProductSpuTimingOnSale")]
        public Types.Product? Product { get; set; }
    }
}
