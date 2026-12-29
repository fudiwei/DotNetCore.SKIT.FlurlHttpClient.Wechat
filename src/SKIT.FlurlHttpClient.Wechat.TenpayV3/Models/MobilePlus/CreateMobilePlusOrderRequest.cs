namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /mobileplus/orders 接口的请求。</para>
    /// </summary>
    public class CreateMobilePlusOrderRequest : WechatTenpayRequest
    {
        public static class Types
        {
            public class Scene
            {
                public static class Types
                {
                    public class MobilePlusInfo
                    {
                        /// <summary>
                        /// 获取或设置车牌号。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("plate_number")]
                        [System.Text.Json.Serialization.JsonPropertyName("plate_number")]
                        public string? PlateNumber { get; set; }

                        /// <summary>
                        /// 获取或设置车牌颜色。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("plate_color")]
                        [System.Text.Json.Serialization.JsonPropertyName("plate_color")]
                        public string? PlateColor { get; set; }

                        /// <summary>
                        /// 获取或设置入站时间。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("start_time")]
                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
                        [System.Text.Json.Serialization.JsonPropertyName("start_time")]
                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
                        public DateTimeOffset StartTime { get; set; }

                        /// <summary>
                        /// 获取或设置出站时间。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("end_time")]
                        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
                        [System.Text.Json.Serialization.JsonPropertyName("end_time")]
                        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
                        public DateTimeOffset EndTime { get; set; }

                        /// <summary>
                        /// 获取或设置通道类型。
                        /// <para>默认值："MOBILE_PLUS"</para>
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("channel_type")]
                        [System.Text.Json.Serialization.JsonPropertyName("channel_type")]
                        public string? ChannelType { get; set; } = "MOBILE_PLUS";

                        /// <summary>
                        /// 获取或设置车辆类型。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("car_type")]
                        [System.Text.Json.Serialization.JsonPropertyName("car_type")]
                        public string? CarType { get; set; }

                        /// <summary>
                        /// 获取或设置入口名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("entrance")]
                        [System.Text.Json.Serialization.JsonPropertyName("entrance")]
                        public string? Entrance { get; set; }

                        /// <summary>
                        /// 获取或设置出口名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("exit")]
                        [System.Text.Json.Serialization.JsonPropertyName("exit")]
                        public string? Exit { get; set; }

                        /// <summary>
                        /// 获取或设置承载人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("carrying_capacity")]
                        [System.Text.Json.Serialization.JsonPropertyName("carrying_capacity")]
                        public int? CarryingCapacity { get; set; }

                        /// <summary>
                        /// 获取或设置荷载范围字符串。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("carrying_range")]
                        [System.Text.Json.Serialization.JsonPropertyName("carrying_range")]
                        public string? CarryingRangeString { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置高速手机场景信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("mobile_plus_info")]
                [System.Text.Json.Serialization.JsonPropertyName("mobile_plus_info")]
                public Types.MobilePlusInfo? MobilePlusInfo { get; set; }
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
        /// 获取或设置用户 OpenId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("openid")]
        [System.Text.Json.Serialization.JsonPropertyName("openid")]
        public string? OpenId { get; set; }

        /// <summary>
        /// 获取或设置商户订单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("out_trade_no")]
        [System.Text.Json.Serialization.JsonPropertyName("out_trade_no")]
        public string? OutTradeNumber { get; set; }

        /// <summary>
        /// 获取或设置商品描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("body")]
        [System.Text.Json.Serialization.JsonPropertyName("body")]
        public string? Body { get; set; }

        /// <summary>
        /// 获取或设置商品信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("detail")]
        [System.Text.Json.Serialization.JsonPropertyName("detail")]
        public string? Detail { get; set; }

        /// <summary>
        /// 获取或设置附加数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("attach")]
        [System.Text.Json.Serialization.JsonPropertyName("attach")]
        public string? Attachment { get; set; }

        /// <summary>
        /// 获取或设置回调通知地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("notify_url")]
        [System.Text.Json.Serialization.JsonPropertyName("notify_url")]
        public string? NotifyUrl { get; set; }

        /// <summary>
        /// 获取或设置订单优惠标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("goods_tag")]
        [System.Text.Json.Serialization.JsonPropertyName("goods_tag")]
        public string? GoodsTag { get; set; }

        /// <summary>
        /// 获取或设置签约协议号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("contract_no")]
        [System.Text.Json.Serialization.JsonPropertyName("contract_no")]
        public string? ContractNumber { get; set; }

        /// <summary>
        /// 获取或设置总金额（单位：分）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("total_fee")]
        [System.Text.Json.Serialization.JsonPropertyName("total_fee")]
        public int TotalFee { get; set; }

        /// <summary>
        /// 获取或设置币种。
        /// <para>默认值："CNY"</para>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("currency")]
        [System.Text.Json.Serialization.JsonPropertyName("currency")]
        public string? Currency { get; set; } = "CNY";

        /// <summary>
        /// 获取或设置场景信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("scene_info")]
        [System.Text.Json.Serialization.JsonPropertyName("scene_info")]
        public Types.Scene? Scene { get; set; }

        /// <summary>
        /// 获取或设置用户终端 IP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("client_ip")]
        [System.Text.Json.Serialization.JsonPropertyName("client_ip")]
        public string? ClientIp { get; set; }

        /// <summary>
        /// 获取或设置商户端设备号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("device_id")]
        [System.Text.Json.Serialization.JsonPropertyName("device_id")]
        public string? DeviceId { get; set; }

        /// <summary>
        /// 获取或设置商户侧用户标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("outer_id")]
        [System.Text.Json.Serialization.JsonPropertyName("outer_id")]
        public string? OutUserCode { get; set; }

        /// <summary>
        /// 获取或设置接口版本号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("version")]
        [System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }
    }
}
