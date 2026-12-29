namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [GET] /mobileplus/orders/out-trade-no/{out_trade_no} 接口的响应。</para>
    /// </summary>
    public class GetMobilePlusOrderByOutTradeNumberResponse : WechatTenpayResponse
    {
        public static class Types
        {
            public class Payer
            {
                /// <summary>
                /// 获取或设置用户 OpenId。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("openid")]
                [System.Text.Json.Serialization.JsonPropertyName("openid")]
                public string? OpenId { get; set; }
            }

            public class Amount
            {
                /// <summary>
                /// 获取或设置总金额（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("total")]
                [System.Text.Json.Serialization.JsonPropertyName("total")]
                public int Total { get; set; }

                /// <summary>
                /// 获取或设置币种。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("currency")]
                [System.Text.Json.Serialization.JsonPropertyName("currency")]
                public string? Currency { get; set; }
            }

            public class Scene
            {
                public static class Types
                {
                    public class MobilePlusInfo : CreateMobilePlusOrderRequest.Types.Scene.Types.MobilePlusInfo
                    {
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

        internal static class Converters
        {
            public sealed class ResponsePropertyDetailNewtonsoftJsonConverter : Newtonsoft.Json.JsonConverter
            {
                public override bool CanConvert(Type objectType)
                {
                    return objectType == typeof(object);
                }

                public override object? ReadJson(Newtonsoft.Json.JsonReader reader, Type objectType, object? existingValue, Newtonsoft.Json.JsonSerializer serializer)
                {
                    if (reader.TokenType == Newtonsoft.Json.JsonToken.Null)
                        return null;
                    if (reader.TokenType == Newtonsoft.Json.JsonToken.String)
                        return serializer.Deserialize<string>(reader);
                    if (reader.TokenType == Newtonsoft.Json.JsonToken.StartObject)
                        return serializer.Deserialize<Dictionary<string, object>>(reader);

                    throw new Newtonsoft.Json.JsonSerializationException($"Unexpected token type '{reader.TokenType}' when deserializing. Path '{reader.Path}'.");
                }

                public override void WriteJson(Newtonsoft.Json.JsonWriter writer, object? value, Newtonsoft.Json.JsonSerializer serializer)
                {
                    if (value is null)
                        writer.WriteNull();
                    else if (value is string detail)
                        serializer.Serialize(writer, detail);
                    else if (value is Dictionary<string, object> errorDetail)
                        serializer.Serialize(writer, errorDetail);
                    else
                        throw new Newtonsoft.Json.JsonSerializationException($"Unexpected value type '{value.GetType()}' when serializing.");
                }
            }

            public sealed class ResponsePropertyDetailSystemTextJsonConverter : System.Text.Json.Serialization.JsonConverter<object>
            {
                public override object? Read(ref System.Text.Json.Utf8JsonReader reader, Type typeToConvert, System.Text.Json.JsonSerializerOptions options)
                {
                    if (reader.TokenType == System.Text.Json.JsonTokenType.Null)
                        return null;
                    if (reader.TokenType == System.Text.Json.JsonTokenType.String)
                        return reader.GetString();
                    if (reader.TokenType == System.Text.Json.JsonTokenType.StartObject)
                        return System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(ref reader, options);

                    throw new System.Text.Json.JsonException($"Unexpected JSON token type '{reader.TokenType}' when reading.");
                }

                public override void Write(System.Text.Json.Utf8JsonWriter writer, object value, System.Text.Json.JsonSerializerOptions options)
                {
                    if (value is string detail)
                        writer.WriteStringValue(detail);
                    else if (value is Dictionary<string, object> errorDetail)
                        System.Text.Json.JsonSerializer.Serialize(writer, errorDetail, options);
                    else
                        throw new System.Text.Json.JsonException($"Unexpected value type '{value.GetType()}' when writing.");
                }
            }
        }

        /// <summary>
        /// 获取或设置微信商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("mchid")]
        public string? MerchantId { get; set; }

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
        /// 获取或设置微信支付订单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("transaction_id")]
        [System.Text.Json.Serialization.JsonPropertyName("transaction_id")]
        public string? TransactionId { get; set; }

        /// <summary>
        /// 获取或设置交易类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("trade_type")]
        [System.Text.Json.Serialization.JsonPropertyName("trade_type")]
        public string? TradeType { get; set; }

        /// <summary>
        /// 获取或设置交易状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("trade_state")]
        [System.Text.Json.Serialization.JsonPropertyName("trade_state")]
        public string? TradeState { get; set; }

        /// <summary>
        /// 获取或设置交易状态描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("trade_state_desc")]
        [System.Text.Json.Serialization.JsonPropertyName("trade_state_desc")]
        public string? TradeStateDescription { get; set; }

        /// <summary>
        /// 获取或设置付款银行类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("bank_type")]
        [System.Text.Json.Serialization.JsonPropertyName("bank_type")]
        public string? BankType { get; set; }

        /// <summary>
        /// 获取或设置商品描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("body")]
        [System.Text.Json.Serialization.JsonPropertyName("body")]
        public string? Body { get; set; }

        /// <summary>
        /// 获取或设置商品信息。
        /// <para>序列化时不能与 <see cref="ErrorDetail"/> 同时非空。</para>
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string? Detail { get; set; }

        /// <summary>
        /// 获取或设置附加数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("attach")]
        [System.Text.Json.Serialization.JsonPropertyName("attach")]
        public string? Attachment { get; set; }

        /// <summary>
        /// 获取或设置支付完成时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("success_time")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.RFC3339DateTimeOffsetConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("success_time")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.RFC3339DateTimeOffsetConverter))]
        public DateTimeOffset? SuccessTime { get; set; }

        /// <summary>
        /// 获取或设置签约协议号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("contract_no")]
        [System.Text.Json.Serialization.JsonPropertyName("contract_no")]
        public string? ContractNumber { get; set; }

        /// <summary>
        /// 获取或设置支付者信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("payer")]
        [System.Text.Json.Serialization.JsonPropertyName("payer")]
        public Types.Payer? Payer { get; set; }

        /// <summary>
        /// 获取或设置金额信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("amount")]
        [System.Text.Json.Serialization.JsonPropertyName("amount")]
        public Types.Amount? Amount { get; set; }

        /// <summary>
        /// 获取或设置场景信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("scene_info")]
        [System.Text.Json.Serialization.JsonPropertyName("scene_info")]
        public Types.Scene? Scene { get; set; }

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

        /// <inheritdoc/>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public override Dictionary<string, object>? ErrorDetail
        {
            get { return base.ErrorDetail; }
            set { base.ErrorDetail = value; }
        }

        [Newtonsoft.Json.JsonProperty("detail")]
        [Newtonsoft.Json.JsonConverter(typeof(Converters.ResponsePropertyDetailNewtonsoftJsonConverter))]
        [System.Text.Json.Serialization.JsonInclude]
        [System.Text.Json.Serialization.JsonPropertyName("detail")]
        [System.Text.Json.Serialization.JsonConverter(typeof(Converters.ResponsePropertyDetailSystemTextJsonConverter))]
        private object? _InternalDetail
        {
            get
            {
                if (Detail is not null && ErrorDetail is not null)
                    throw new InvalidOperationException("Property 'Detail' and 'ErrorDetail' cannot both be set.");

                return Detail ?? (object?)ErrorDetail;
            }
            set
            {
                if (value is not null && value is not string && value is not Dictionary<string, object>)
                    throw new ArgumentException("The value must be a string or a dictionary.", nameof(value));

                Detail = value as string;
                ErrorDetail = value as Dictionary<string, object>;
            }
        }
    }
}
