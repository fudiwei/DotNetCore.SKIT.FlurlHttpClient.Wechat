namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/logistics/ewaybill/supplier_delegation/get_my_delegations 接口的响应。</para>
    /// </summary>
    public class ChannelsECLogisticsEWaybillSupplierDelegationGetMyDelegationsResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Delegation
            {
                /// <summary>
                /// 获取或设置小店 AppId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("appid")]
                [System.Text.Json.Serialization.JsonPropertyName("appid")]
                public string? AppId { get; set; }

                /// <summary>
                /// 获取或设置关系状态。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("status")]
                [System.Text.Json.Serialization.JsonPropertyName("status")]
                public int Status { get; set; }

                /// <summary>
                /// 获取或设置关系生效时间戳。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("effective_time")]
                [System.Text.Json.Serialization.JsonPropertyName("effective_time")]
                public long EffectiveTimestamp { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置委托关系列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("delegation_list")]
        [System.Text.Json.Serialization.JsonPropertyName("delegation_list")]
        public List<Types.Delegation>? DelegationList { get; set; }
    }
}
