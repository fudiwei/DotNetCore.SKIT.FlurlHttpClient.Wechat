namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/logistics/ewaybill/supplier_delegation/get_my_delegations 接口的请求。</para>
    /// </summary>
    public class ChannelsECLogisticsEWaybillSupplierDelegationGetMyDelegationsRequest : WechatApiRequest, IInferable<ChannelsECLogisticsEWaybillSupplierDelegationGetMyDelegationsRequest, ChannelsECLogisticsEWaybillSupplierDelegationGetMyDelegationsResponse>
    {
        /// <summary>
        /// 获取或设置查询角色。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("role")]
        [System.Text.Json.Serialization.JsonPropertyName("role")]
        public int Role { get; set; }

        /// <summary>
        /// 获取或设置关系状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("status")]
        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public int? Status { get; set; }

        /// <summary>
        /// 获取或设置分页起始位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("offset")]
        [System.Text.Json.Serialization.JsonPropertyName("offset")]
        public int? Offset { get; set; }

        /// <summary>
        /// 获取或设置分页每页数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("limit")]
        [System.Text.Json.Serialization.JsonPropertyName("limit")]
        public int? Limit { get; set; }
    }
}
