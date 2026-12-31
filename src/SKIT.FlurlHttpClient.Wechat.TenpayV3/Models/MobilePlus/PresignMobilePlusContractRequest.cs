namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /mobileplus/contract/presign 接口的请求。</para>
    /// </summary>
    public class PresignMobilePlusContractRequest : WechatTenpayRequest
    {
        public static class Types
        {
            public class Plate
            {
                /// <summary>
                /// 获取或设置车牌号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("plate_no")]
                [System.Text.Json.Serialization.JsonPropertyName("plate_no")]
                public string? PlateNumber { get; set; }

                /// <summary>
                /// 获取或设置车牌颜色。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("plate_color")]
                [System.Text.Json.Serialization.JsonPropertyName("plate_color")]
                public string? PlateColor { get; set; }

                /// <summary>
                /// 获取或设置车辆类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("car_type")]
                [System.Text.Json.Serialization.JsonPropertyName("car_type")]
                public string? CarType { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置子商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sub_mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("sub_mchid")]
        public string? SubMerchantId { get; set; }

        /// <summary>
        /// 获取或设置微信 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("appid")]
        [System.Text.Json.Serialization.JsonPropertyName("appid")]
        public string? AppId { get; set; }

        /// <summary>
        /// 获取或设置子商户微信 AppId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sub_appid")]
        [System.Text.Json.Serialization.JsonPropertyName("sub_appid")]
        public string? SubAppId { get; set; }

        /// <summary>
        /// 获取或设置委托代扣模板 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("plan_id")]
        [System.Text.Json.Serialization.JsonPropertyName("plan_id")]
        public string? PlanId { get; set; }

        /// <summary>
        /// 获取或设置用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("openid")]
        [System.Text.Json.Serialization.JsonPropertyName("openid")]
        public string? OpenId { get; set; }

        /// <summary>
        /// 获取或设置子商户用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sub_openid")]
        [System.Text.Json.Serialization.JsonPropertyName("sub_openid")]
        public string? SubOpenId { get; set; }

        /// <summary>
        /// 获取或设置商户签约协议号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_contract_code")]
        [System.Text.Json.Serialization.JsonPropertyName("out_contract_code")]
        public string? OutContractCode { get; set; }

        /// <summary>
        /// 获取或设置回调通知地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("notify_url")]
        [System.Text.Json.Serialization.JsonPropertyName("notify_url")]
        public string? NotifyUrl { get; set; }

        /// <summary>
        /// 获取或设置签约场景。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sign_scene")]
        [System.Text.Json.Serialization.JsonPropertyName("sign_scene")]
        public string? SignScene { get; set; }

        /// <summary>
        /// 获取或设置车牌信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("plate")]
        [System.Text.Json.Serialization.JsonPropertyName("plate")]
        public Types.Plate? Plate { get; set; }
    }
}
