namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /pay-devices/open-scenario-speaker/{device_sn}/prebind 接口的响应。</para>
    /// </summary>
    public class PrebindPayDeviceOpenScenarioSpeakerResponse : WechatTenpayResponse
    {
        /// <summary>
        /// 获取或设置设备序列号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("device_sn")]
        [System.Text.Json.Serialization.JsonPropertyName("device_sn")]
        public string? DeviceSerialNumber { get; set; }

        /// <summary>
        /// 获取或设置收款链接。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("code_url")]
        [System.Text.Json.Serialization.JsonPropertyName("code_url")]
        public string? CodeUrl { get; set; }

        /// <summary>
        /// 获取或设置绑定状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("bind_state")]
        [System.Text.Json.Serialization.JsonPropertyName("bind_state")]
        public string? BindState { get; set; }
    }
}
