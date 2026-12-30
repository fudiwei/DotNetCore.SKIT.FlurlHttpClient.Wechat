namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/subsidy/query_invoicing_info 接口的响应。</para>
    /// </summary>
    public class ChannelsECSubsidyQueryInvoicingInfoResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Data
            {
                /// <summary>
                /// 获取或设置发票抬头。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("name")]
                [System.Text.Json.Serialization.JsonPropertyName("name")]
                public string? Name { get; set; }

                /// <summary>
                /// 获取或设置发票税号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("tax_no")]
                [System.Text.Json.Serialization.JsonPropertyName("tax_no")]
                public string? TaxNumber { get; set; }

                /// <summary>
                /// 获取或设置购买人电话。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("buyer_phone")]
                [System.Text.Json.Serialization.JsonPropertyName("buyer_phone")]
                public string? BuyerPhoneNumber { get; set; }

                /// <summary>
                /// 获取或设置微信支付单号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("transaction_id")]
                [System.Text.Json.Serialization.JsonPropertyName("transaction_id")]
                public string? TransactionId { get; set; }

                /// <summary>
                /// 获取或设置用户实付金额（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("payment_amount")]
                [System.Text.Json.Serialization.JsonPropertyName("payment_amount")]
                public int PaymentAmount { get; set; }

                /// <summary>
                /// 获取或设置国家补贴金额（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("subsidy_amount")]
                [System.Text.Json.Serialization.JsonPropertyName("subsidy_amount")]
                public int SubsidyAmount { get; set; }

                /// <summary>
                /// 获取或设置商家让利金额（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("give_profit_amount")]
                [System.Text.Json.Serialization.JsonPropertyName("give_profit_amount")]
                public int GiveProfitAmount { get; set; }

                /// <summary>
                /// 获取或设置开票总金额（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("invoice_total_amount")]
                [System.Text.Json.Serialization.JsonPropertyName("invoice_total_amount")]
                public int InvoiceTotalAmount { get; set; }

                /// <summary>
                /// 获取或设置是否已上传发票信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("is_invoice_uploaded")]
                [System.Text.Json.Serialization.JsonPropertyName("is_invoice_uploaded")]
                public bool IsInvoiceUploaded { get; set; }

                /// <summary>
                /// 获取或设置商品名称。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("goods_name")]
                [System.Text.Json.Serialization.JsonPropertyName("goods_name")]
                public string? GoodsName { get; set; }

                /// <summary>
                /// 获取或设置商品型号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("goods_model")]
                [System.Text.Json.Serialization.JsonPropertyName("goods_model")]
                public string? GoodsModel { get; set; }

                /// <summary>
                /// 获取或设置商品品牌。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("brand_name")]
                [System.Text.Json.Serialization.JsonPropertyName("brand_name")]
                public string? BrandName { get; set; }

                /// <summary>
                /// 获取或设置能效或水效等级。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("efficiency")]
                [System.Text.Json.Serialization.JsonPropertyName("efficiency")]
                public string? EfficiencyLevel { get; set; }

                /// <summary>
                /// 获取或设置商品条形码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("bar_code")]
                [System.Text.Json.Serialization.JsonPropertyName("bar_code")]
                public string? BarCode { get; set; }

                /// <summary>
                /// 获取或设置商品 SN 码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("sn_code")]
                [System.Text.Json.Serialization.JsonPropertyName("sn_code")]
                public string? SNCode { get; set; }

                /// <summary>
                /// 获取或设置商品 IMEI1 码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("imei1")]
                [System.Text.Json.Serialization.JsonPropertyName("imei1")]
                public string? IMEI1Code { get; set; }

                /// <summary>
                /// 获取或设置商品 IMEI2 码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("imei2")]
                [System.Text.Json.Serialization.JsonPropertyName("imei2")]
                public string? IMEI2Code { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置返回数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data")]
        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public Types.Data? Data { get; set; }
    }
}
