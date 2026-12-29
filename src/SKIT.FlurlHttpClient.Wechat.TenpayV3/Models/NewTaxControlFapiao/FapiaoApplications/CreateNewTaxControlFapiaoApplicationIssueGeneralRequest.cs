namespace SKIT.FlurlHttpClient.Wechat.TenpayV3.Models
{
    /// <summary>
    /// <para>表示 [POST] /new-tax-control-fapiao/fapiao-applications/issue-general 接口的请求。</para>
    /// </summary>
    [WechatTenpaySensitive]
    public class CreateNewTaxControlFapiaoApplicationIssueGeneralRequest : WechatTenpayRequest
    {
        public static class Types
        {
            public class Buyer : CreateNewTaxControlFapiaoApplicationRequest.Types.Buyer
            {
            }

            public abstract class __zz__FapiaoInfo
            {
                /// <summary>
                /// 获取或设置商户发票单号。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("fapiao_id")]
                [System.Text.Json.Serialization.JsonPropertyName("fapiao_id")]
                public string? FapiaoId { get; set; }

                /// <summary>
                /// 获取或设置总价税合计（单位：分）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("total_amount")]
                [System.Text.Json.Serialization.JsonPropertyName("total_amount")]
                public int TotalAmount { get; set; }

                /// <summary>
                /// 获取或设置出口业务适用政策代码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("export_business_policy_code")]
                [System.Text.Json.Serialization.JsonPropertyName("export_business_policy_code")]
                public int? ExportBusinessPolicyCode { get; set; }

                /// <summary>
                /// 获取或设置增值税即征即退代码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("vat_refund_levy_code")]
                [System.Text.Json.Serialization.JsonPropertyName("vat_refund_levy_code")]
                public int? VATRefundLevyCode { get; set; }

                /// <summary>
                /// 获取或设置减按征税类型代码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("subtract_tax_levy_code")]
                [System.Text.Json.Serialization.JsonPropertyName("subtract_tax_levy_code")]
                public string? SubtractTaxLevyCode { get; set; }

                /// <summary>
                /// 获取或设置开票人 ID。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("billing_person_id")]
                [System.Text.Json.Serialization.JsonPropertyName("billing_person_id")]
                public string? BillingPersonId { get; set; }

                /// <summary>
                /// 获取或设置开票人姓名。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("billing_person")]
                [System.Text.Json.Serialization.JsonPropertyName("billing_person")]
                public string? BillingPersonName { get; set; }

                /// <summary>
                /// 获取或设置开具发票类型。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("fapiao_bill_type")]
                [System.Text.Json.Serialization.JsonPropertyName("fapiao_bill_type")]
                public string? FapiaoBillType { get; set; }

                /// <summary>
                /// 获取或设置备注信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("remark")]
                [System.Text.Json.Serialization.JsonPropertyName("remark")]
                public string? Remark { get; set; }
            }

            public class FapiaoInfo : __zz__FapiaoInfo
            {
                public static class Types
                {
                    public class Item
                    {
                        /// <summary>
                        /// 获取或设置货物或应税劳务或服务编码。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("tax_code")]
                        [System.Text.Json.Serialization.JsonPropertyName("tax_code")]
                        public string? TaxCode { get; set; }

                        /// <summary>
                        /// 获取或设置货物或应税劳务或服务名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("goods_name")]
                        [System.Text.Json.Serialization.JsonPropertyName("goods_name")]
                        public string? GoodsName { get; set; }

                        /// <summary>
                        /// 获取或设置规格型号。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("specification")]
                        [System.Text.Json.Serialization.JsonPropertyName("specification")]
                        public string? Specification { get; set; }

                        /// <summary>
                        /// 获取或设置单位。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("unit")]
                        [System.Text.Json.Serialization.JsonPropertyName("unit")]
                        public string? Unit { get; set; }

                        /// <summary>
                        /// 获取或设置数量。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("quantity")]
                        [System.Text.Json.Serialization.JsonPropertyName("quantity")]
                        public int Quantity { get; set; }

                        /// <summary>
                        /// 获取或设置单行合计（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("total_amount")]
                        [System.Text.Json.Serialization.JsonPropertyName("total_amount")]
                        public int TotalAmount { get; set; }

                        /// <summary>
                        /// 获取或设置税率（单位：万分数）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("tax_rate")]
                        [System.Text.Json.Serialization.JsonPropertyName("tax_rate")]
                        public int? TaxRate { get; set; }

                        /// <summary>
                        /// 获取或设置是否是折扣行。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("discount")]
                        [System.Text.Json.Serialization.JsonPropertyName("discount")]
                        public bool IsDiscount { get; set; }

                        /// <summary>
                        /// 获取或设置优惠政策标识。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("preferential_policy_code")]
                        [System.Text.Json.Serialization.JsonPropertyName("preferential_policy_code")]
                        public int? PreferentialPolicyCode { get; set; }
                    }

                    public class Transaction
                    {
                        /// <summary>
                        /// 获取或设置支付渠道。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_channel")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_channel")]
                        public string? PayChannel { get; set; }

                        /// <summary>
                        /// 获取或设置微信支付交易单号。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("transaction_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("transaction_id")]
                        public string? TransactionId { get; set; }

                        /// <summary>
                        /// 获取或设置商户订单号。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("out_trade_no")]
                        [System.Text.Json.Serialization.JsonPropertyName("out_trade_no")]
                        public string? OutTradeNumber { get; set; }

                        /// <summary>
                        /// 获取或设置交易金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("amount")]
                        [System.Text.Json.Serialization.JsonPropertyName("amount")]
                        public int Amount { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置发票行列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("items")]
                [System.Text.Json.Serialization.JsonPropertyName("items")]
                public List<Types.Item>? ItemList { get; set; }

                /// <summary>
                /// 获取或设置交易信息列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("transaction_information")]
                [System.Text.Json.Serialization.JsonPropertyName("transaction_information")]
                public List<Types.Transaction>? TransactionList { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置子商户号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("sub_mchid")]
        [System.Text.Json.Serialization.JsonPropertyName("sub_mchid")]
        public string? SubMerchantId { get; set; }

        /// <summary>
        /// 获取或设置发票申请单号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("fapiao_apply_id")]
        [System.Text.Json.Serialization.JsonPropertyName("fapiao_apply_id")]
        public string? FapiaoApplyId { get; set; }

        /// <summary>
        /// 获取或设置购买方信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("buyer_information")]
        [System.Text.Json.Serialization.JsonPropertyName("buyer_information")]
        public Types.Buyer? Buyer { get; set; }

        /// <summary>
        /// 获取或设置电子发票信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("fapiao_information")]
        [System.Text.Json.Serialization.JsonPropertyName("fapiao_information")]
        public Types.FapiaoInfo? FapiaoInfo { get; set; }
    }
}
