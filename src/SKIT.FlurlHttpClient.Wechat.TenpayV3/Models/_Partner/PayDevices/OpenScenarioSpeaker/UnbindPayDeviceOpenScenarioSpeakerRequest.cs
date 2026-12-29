namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /pay-devices/open-scenario-speaker/{device_sn}/unbind 接口的请求。</para>
    /// </summary>
    public class UnbindPayDeviceOpenScenarioSpeakerRequest : WechatTenpayRequest
    {
        /// <summary>
        /// 获取或设置设备序列号。
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public string? DeviceSerialNumber { get; set; }
    }
}
