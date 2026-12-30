namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/supplier/relation/accept_invitation 接口的请求。</para>
    /// </summary>
    public class ChannelsECSupplierRelationAcceptInvitationRequest : WechatApiRequest, IInferable<ChannelsECSupplierRelationAcceptInvitationRequest, ChannelsECSupplierRelationAcceptInvitationResponse>
    {
        /// <summary>
        /// 获取或设置发起关联的小店 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ec_appid")]
        [System.Text.Json.Serialization.JsonPropertyName("ec_appid")]
        public string? ShopAppId { get; set; }

        /// <summary>
        /// 获取或设置第三方服务商 ServiceId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("service_id")]
        [System.Text.Json.Serialization.JsonPropertyName("service_id")]
        public int? ServiceId { get; set; }

        /// <summary>
        /// 获取或设置备注信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("remark")]
        [System.Text.Json.Serialization.JsonPropertyName("remark")]
        public string? Remark { get; set; }
    }
}
