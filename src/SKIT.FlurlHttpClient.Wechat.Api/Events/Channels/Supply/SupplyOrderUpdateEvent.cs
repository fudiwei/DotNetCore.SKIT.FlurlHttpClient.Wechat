namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.supply_order_update" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/supplier/notify/supply-order/supply_order_update.html ]]>
    /// </para>
    /// </summary>
    public class SupplyOrderUpdateEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置供货单 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("supply_order_id")]
        [System.Text.Json.Serialization.JsonPropertyName("supply_order_id")]
        [System.Xml.Serialization.XmlElement("supply_order_id")]
        public string? SupplyOrderId { get; set; }

        /// <summary>
        /// 获取或设置更新时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("update_time")]
        [System.Text.Json.Serialization.JsonPropertyName("update_time")]
        [System.Xml.Serialization.XmlElement("update_time")]
        public long UpdateTimestamp { get; set; }
    }
}
