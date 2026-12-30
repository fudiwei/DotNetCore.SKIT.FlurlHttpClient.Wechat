namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/compass/shop/transaction/analysis 接口的响应。</para>
    /// </summary>
    public class ChannelsECCompassShopTransactionAnalysisResponse : WechatApiResponse
    {
        public static class Types
        {
            public class Dimension
            {
                public static class Types
                {
                    public class Axis
                    {
                        /// <summary>
                        /// 获取或设置维度名。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("dim")]
                        [System.Text.Json.Serialization.JsonPropertyName("dim")]
                        public string? Dimension { get; set; }

                        /// <summary>
                        /// 获取或设置维度值。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("dim_value")]
                        [System.Text.Json.Serialization.JsonPropertyName("dim_value")]
                        public string? DimensionValue { get; set; }
                    }

                    public class Metric
                    {
                        /// <summary>
                        /// 获取或设置成交金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMV { get; set; }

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
                        /// 获取或设置商品点击人数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_click_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_click_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int ProductClickUV { get; set; }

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
                        [Newtonsoft.Json.JsonProperty("create_order_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("create_order_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int CreateOrderUV { get; set; }

                        /// <summary>
                        /// 获取或设置客单价（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv_per_uv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv_per_uv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMVPerUV { get; set; }

                        /// <summary>
                        /// 获取或设置成交退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayRefundGMV { get; set; }

                        /// <summary>
                        /// 获取或设置退款金额（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("refund_gmv")]
                        [System.Text.Json.Serialization.JsonPropertyName("refund_gmv")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long RefundGMV { get; set; }

                        /// <summary>
                        /// 获取或设置动销商品数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_product_id_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_product_id_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayProductIdCount { get; set; }

                        /// <summary>
                        /// 获取或设置成交件数。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public int PayProductCount { get; set; }

                        /// <summary>
                        /// 获取或设置件单价（单位：分）。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("pay_gmv_per_product_cnt")]
                        [System.Text.Json.Serialization.JsonPropertyName("pay_gmv_per_product_cnt")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long PayGMVPerProductCount { get; set; }
                    }

                    public class Category
                    {
                        /// <summary>
                        /// 获取或设置一级品类 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cat_id_1_")]
                        [System.Text.Json.Serialization.JsonPropertyName("cat_id_1_")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long CategoryId1 { get; set; }

                        /// <summary>
                        /// 获取或设置二级品类 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cat_id_2_")]
                        [System.Text.Json.Serialization.JsonPropertyName("cat_id_2_")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long CategoryId2 { get; set; }

                        /// <summary>
                        /// 获取或设置三级品类 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cat_id_3_")]
                        [System.Text.Json.Serialization.JsonPropertyName("cat_id_3_")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long CategoryId3 { get; set; }

                        /// <summary>
                        /// 获取或设置一级品类名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cat_name_1")]
                        [System.Text.Json.Serialization.JsonPropertyName("cat_name_1")]
                        public string? CategoryName1 { get; set; }

                        /// <summary>
                        /// 获取或设置二级品类名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cat_name_2")]
                        [System.Text.Json.Serialization.JsonPropertyName("cat_name_2")]
                        public string? CategoryName2 { get; set; }

                        /// <summary>
                        /// 获取或设置三级品类名称。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("cat_name_3")]
                        [System.Text.Json.Serialization.JsonPropertyName("cat_name_3")]
                        public string? CategoryName3 { get; set; }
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
                /// 获取或设置品类信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("category")]
                [System.Text.Json.Serialization.JsonPropertyName("category")]
                public Types.Category? Category { get; set; }
            }

            public class DataStatus
            {
                /// <summary>
                /// 获取或设置错误码。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("errcode")]
                [System.Text.Json.Serialization.JsonPropertyName("errcode")]
                public int ErrorCode { get; set; }

                /// <summary>
                /// 获取或设置错误信息。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("errmsg")]
                [System.Text.Json.Serialization.JsonPropertyName("errmsg")]
                public string? ErrorMessage { get; set; }

                /// <summary>
                /// 获取或设置是否做过产出检查。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("checked")]
                [System.Text.Json.Serialization.JsonPropertyName("checked")]
                public bool IsChecked { get; set; }

                /// <summary>
                /// 获取或设置被检查的日期字符串（格式：yyyy-MM-dd）。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("yesterday")]
                [System.Text.Json.Serialization.JsonPropertyName("yesterday")]
                public string? YesterdayDateString { get; set; }

                /// <summary>
                /// 获取或设置昨天的离线数据是否已产出。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("yesterday_ready")]
                [System.Text.Json.Serialization.JsonPropertyName("yesterday_ready")]
                public bool? IsYesterdayReady { get; set; }
            }
        }

        /// <summary>
        /// 获取或设置维度数据列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("dimension_list")]
        [System.Text.Json.Serialization.JsonPropertyName("dimension_list")]
        public List<Types.Dimension>? DimensionList { get; set; }

        /// <summary>
        /// 获取或设置数据延迟标记。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("data_status")]
        [System.Text.Json.Serialization.JsonPropertyName("data_status")]
        public Types.DataStatus? DataStatus { get; set; }
    }
}
