namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/subsidy/upload_invoice_file 接口的请求。</para>
    /// </summary>
    public class ChannelsECSubsidyUploadInvoiceFileRequest : WechatApiRequest, IInferable<ChannelsECSubsidyUploadInvoiceFileRequest, ChannelsECSubsidyUploadInvoiceFileResponse>
    {
        /// <summary>
        /// 获取或设置发票文件 URL。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("file_link")]
        [System.Text.Json.Serialization.JsonPropertyName("file_link")]
        public string? FileUrl { get; set; }
    }
}
