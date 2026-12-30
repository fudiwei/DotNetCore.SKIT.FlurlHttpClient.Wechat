namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/product/analysis 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopProductAnalysisResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Dimension
            {
                public static class Types
                {
                    public class Axis : ChannelsECCompassShopTransactionAnalysisResponse.Types.Dimension.Types.Axis
                    {
                    }

                    public class Metric
                    {
                        /// <summary>
                        /// 获取或设置商品点击人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductClickUV { get; set; }

                        /// <summary>
                        /// 获取或设置商品点击次数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductClickCount { get; set; }

                        /// <summary>
                        /// 获取或设置下单金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("create_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("create_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long CreateGMV { get; set; }

                        /// <summary>
                        /// 获取或设置下单订单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("create_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("create_order_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int CreateOrderCount { get; set; }

                        /// <summary>
                        /// 获取或设置下单人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("create_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("create_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int CreateUV { get; set; }

                        /// <summary>
                        /// 获取或设置下单件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("create_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("create_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int CreateProductCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMV { get; set; }

                        /// <summary>
                        /// 获取或设置剔除退款后的成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv_after_refund")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv_after_refund")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMVAfterRefund { get; set; }

                        /// <summary>
                        /// 获取或设置成交订单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_order_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayOrderCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayUV { get; set; }

                        /// <summary>
                        /// 获取或设置成交件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayProductCount { get; set; }

                        /// <summary>
                        /// 获取或设置加购成交人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("add_shop_cart_pay_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("add_shop_cart_pay_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int AddShopCartPayUV { get; set; }

                        /// <summary>
                        /// 获取或设置加购支付转化率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("add_shop_cart_pay_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("add_shop_cart_pay_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal AddShopCartPayRatio { get; set; }

                        /// <summary>
                        /// 获取或设置购物车成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("add_shop_cart_pay_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("add_shop_cart_pay_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long AddShopCartPayGMV { get; set; }

                        /// <summary>
                        /// 获取或设置客单价（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv_per_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv_per_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMVPerUV { get; set; }

                        /// <summary>
                        /// 获取或设置点击成交率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_to_pay_cnt_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_to_pay_cnt_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal ProductClickToPayCountRatio { get; set; }

                        /// <summary>
                        /// 获取或设置动销达人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_finder_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_finder_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayFinderCount { get; set; }

                        /// <summary>
                        /// 获取或设置差评率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("neg_evaluation_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("neg_evaluation_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal NegativeEvaluationRatio { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayRefundGMV { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayRefundUV { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款订单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_order_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayRefundOrderCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款率。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_order_ratio")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_order_ratio")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public decimal PayRefundOrderRatio { get; set; }

                        /// <summary>
                        /// 获取或设置退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long RefundGMV { get; set; }

                        /// <summary>
                        /// 获取或设置退款件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int RefundProductCount { get; set; }

                        /// <summary>
                        /// 获取或设置退款订单数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_order_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_order_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int RefundOrderCount { get; set; }

                        /// <summary>
                        /// 获取或设置退款人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int RefundUV { get; set; }

                        /// <summary>
                        /// 获取或设置实际服务费支出（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("platform_actual_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("platform_actual_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PlatformActualCommission { get; set; }

                        /// <summary>
                        /// 获取或设置实际达人佣金支出（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("finderuin_actual_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("finderuin_actual_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long FinderUinActualCommission { get; set; }

                        /// <summary>
                        /// 获取或设置实际团长佣金支出（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("captain_actual_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("captain_actual_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long CaptainActualCommission { get; set; }

                        /// <summary>
                        /// 获取或设置预估服务费支出（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("platform_predict_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("platform_predict_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PlatformPredictCommission { get; set; }

                        /// <summary>
                        /// 获取或设置预估达人佣金支出（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("finderuin_predict_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("finderuin_predict_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long FinderUinPredictCommission { get; set; }

                        /// <summary>
                        /// 获取或设置预估团长佣金支出（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("captain_predict_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("captain_predict_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long CaptainPredictCommission { get; set; }

                        /// <summary>
                        /// 获取或设置预估佣金（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("predict_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("predict_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PredictCommission { get; set; }

                        /// <summary>
                        /// 获取或设置结算佣金（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("actual_commission")]
                        [System.Text.Json.Serialization.JsonPropertyName("actual_commission")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long ActualCommission { get; set; }
                    }

                    public class ProductInfo
                    {
                        /// <summary>
                        /// 获取或设置商品 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long ProductId { get; set; }

                        /// <summary>
                        /// 获取或设置商品名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_name")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_name")]
                        public string? ProductName { get; set; }

                        /// <summary>
                        /// 获取或设置商品头图 URL。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("img_url")]
                        [System.Text.Json.Serialization.JsonPropertyName("img_url")]
                        public string? ImageUrl { get; set; }

                        /// <summary>
                        /// 获取或设置商品售价（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("selling_price")]
                        [System.Text.Json.Serialization.JsonPropertyName("selling_price")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int SellingPrice { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置维度坐标列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("axis")]
                [System.Text.Json.Serialization.JsonPropertyName("axis")]
                public List<Types.Axis>? AxisList { get; set; }

                /// <summary>
                /// 获取或设置指标数据。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("metric")]
                [System.Text.Json.Serialization.JsonPropertyName("metric")]
                public Types.Metric? Metric { get; set; }

                /// <summary>
                /// 获取或设置商品信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("product_info")]
                [System.Text.Json.Serialization.JsonPropertyName("product_info")]
                public Types.ProductInfo? ProductInfo { get; set; }
            }

            public class DataStatus : ChannelsECCompassShopTransactionAnalysisResponse.Types.DataStatus
            {
            }
        }

        /// <summary>
        /// 获取或设置维度数据列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("dimension_list")]
        [System.Text.Json.Serialization.JsonPropertyName("dimension_list")]
        public List<Types.Dimension>? DimensionList { get; set; }

        /// <summary>
        /// 获取或设置总数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("total")]
        [System.Text.Json.Serialization.JsonPropertyName("total")]
        public int TotalCount { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
