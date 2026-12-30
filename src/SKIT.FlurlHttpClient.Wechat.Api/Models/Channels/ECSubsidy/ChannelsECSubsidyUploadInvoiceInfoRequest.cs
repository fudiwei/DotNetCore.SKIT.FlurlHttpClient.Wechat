namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/subsidy/upload_invoice_info 接口的请求。</para>
    /// </summary>
    public class ChannelsECSubsidyUploadInvoiceInfoRequest : WechatApiRequest, IInferable<ChannelsECSubsidyUploadInvoiceInfoRequest, ChannelsECSubsidyUploadInvoiceInfoResponse>
    {
        /// <summary>
        /// 获取或设置订单 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("order_id")]
        [System.Text.Json.Serialization.JsonPropertyName("order_id")]
        public string? OrderId { get; set; }

        /// <summary>
        /// 获取或设置发票类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_type")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_type")]
        public string? InvoiceType { get; set; }

        /// <summary>
        /// 获取或设置发票代码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_code")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_code")]
        public string? InvoiceCode { get; set; }

        /// <summary>
        /// 获取或设置发票号码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_no")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_no")]
        public string? InvoiceNumber { get; set; }

        /// <summary>
        /// 获取或设置发票校验码。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_check_code")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_check_code")]
        public string? InvoiceCheckCode { get; set; }

        /// <summary>
        /// 获取或设置开票时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_date")]
        [Newtonsoft.Json.JsonConverter(typeof(SKIT.JsonConv.NewtonsoftJson.Converters.StringifiedNumberConverter))]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_date")]
        [System.Text.Json.Serialization.JsonConverter(typeof(SKIT.JsonConv.SystemTextJson.Converters.StringifiedNumberConverter))]
        public long InvoiceTimestamp { get; set; }

        /// <summary>
        /// 获取或设置发票文件的 MediaId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_media_id")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_media_id")]
        public string? InvoiceMediaId { get; set; }

        /// <summary>
        /// 获取或设置价税合计金额（单位：分）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_total_amount")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_total_amount")]
        public int InvoiceTotalAmount { get; set; }

        /// <summary>
        /// 获取或设置发票税额（单位：分）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_tax_amount")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_tax_amount")]
        public int InvoiceTaxAmount { get; set; }

        /// <summary>
        /// 获取或设置销售企业名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sales_enterprise_name")]
        [System.Text.Json.Serialization.JsonPropertyName("sales_enterprise_name")]
        public string? SalesEnterpriseName { get; set; }

        /// <summary>
        /// 获取或设置销售方纳税人识别号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("tax_payer")]
        [System.Text.Json.Serialization.JsonPropertyName("tax_payer")]
        public string? TaxPayerNumber { get; set; }

        /// <summary>
        /// 获取或设置数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("num")]
        [System.Text.Json.Serialization.JsonPropertyName("num")]
        public int Count { get; set; }

        /// <summary>
        /// 获取或设置货物或应税劳务服务名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("service_name")]
        [System.Text.Json.Serialization.JsonPropertyName("service_name")]
        public string? ServiceName { get; set; }

        /// <summary>
        /// 获取或设置规格型号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("invoice_goods_model")]
        [System.Text.Json.Serialization.JsonPropertyName("invoice_goods_model")]
        public string? InvoiceGoodsModel { get; set; }

        /// <summary>
        /// 获取或设置发票备注。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("remark")]
        [System.Text.Json.Serialization.JsonPropertyName("remark")]
        public string? Remark { get; set; }
    }
}
