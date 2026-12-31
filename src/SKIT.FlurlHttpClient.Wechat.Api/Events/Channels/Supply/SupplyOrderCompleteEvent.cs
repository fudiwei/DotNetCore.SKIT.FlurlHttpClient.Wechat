namespace SKIT.FlurlHttpClient.Wechat.Api.Events
{
    /// <summary>
    /// <para>表示 "EVENT.supply_order_complete" 回调通知事件的数据。</para>
    /// <para>
    /// REF: <br/>
    /// <![CDATA[ https://developers.weixin.qq.com/doc/store/supplier/notify/supply-order/supply_order_complete.html ]]>
    /// </para>
    /// </summary>
    public class SupplyOrderCompleteEvent : WechatApiEvent
    {
        /// <summary>
        /// 获取或设置供货单 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("supply_order_id")]
        [System.Text.Json.Serialization.JsonPropertyName("supply_order_id")]
        [System.Xml.Serialization.XmlElement("supply_order_id")]
        public string? SupplyOrderId { get; set; }
    }
}
