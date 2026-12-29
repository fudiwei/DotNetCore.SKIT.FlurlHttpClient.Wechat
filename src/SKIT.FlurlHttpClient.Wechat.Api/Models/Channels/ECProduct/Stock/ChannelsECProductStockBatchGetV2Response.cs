namespace SKIT.FlurlHttpClient.Wechat.Api.Models
{
    /// <summary>
    /// <para>表示 [POST] /channels/ec/product/stock/batchgetv2 接口的响应。</para>
    /// </summary>
    public class ChannelsECProductStockBatchGetV2Response : WechatApiResponse
    {
        public static class Types
        {
            public class Data
            {
                public static class Types
                {
                    public class ProductStock
                    {
                        public static class Types
                        {
                            public class SKUStock : ChannelsECProductStockBatchGetResponse.Types.Data.Types.ProductStock.Types.__zz__SKUStock
                            {
                                public static class Types
                                {
                                    public class WarehouseStock : ChannelsECProductStockBatchGetResponse.Types.Data.Types.ProductStock.Types.SKUStock.Types.WarehouseStock
                                    {
                                    }
                                }

                                /// <summary>
                                /// 获取或设置区域库存列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("warehouse_stocks")]
                                [System.Text.Json.Serialization.JsonPropertyName("warehouse_stocks")]
                                public List<Types.WarehouseStock>? WarehouseStock { get; set; }
                            }

                            public class SKUStockType
                            {
                                /// <summary>
                                /// 获取或设置库存类型。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("stock_type")]
                                [System.Text.Json.Serialization.JsonPropertyName("stock_type")]
                                public int StockType { get; set; }

                                /// <summary>
                                /// 获取或设置库存类型 ID。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("stock_type_id")]
                                [System.Text.Json.Serialization.JsonPropertyName("stock_type_id")]
                                public string? StockTypeId { get; set; }

                                /// <summary>
                                /// 获取或设置 SKU 库存列表。
                                /// </summary>
                                [Newtonsoft.Json.JsonProperty("sku_stock")]
                                [System.Text.Json.Serialization.JsonPropertyName("sku_stock")]
                                public List<SKUStock>? SKUStockList { get; set; }
                            }
                        }

                        /// <summary>
                        /// 获取或设置商品 ID。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("product_id")]
                        [System.Text.Json.Serialization.JsonPropertyName("product_id")]
                        [System.Text.Json.Serialization.JsonNumberHandling(System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString)]
                        public long ProductId { get; set; }

                        /// <summary>
                        /// 获取或设置库存状态。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("stock_status")]
                        [System.Text.Json.Serialization.JsonPropertyName("stock_status")]
                        public int StockStatus { get; set; }

                        /// <summary>
                        /// 获取或设置 SKU 库存列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("sku_stock")]
                        [System.Text.Json.Serialization.JsonPropertyName("sku_stock")]
                        public List<Types.SKUStock>? SKUStockList { get; set; }

                        /// <summary>
                        /// 获取或设置 SKU 库存类型列表。
                        /// </summary>
                        [Newtonsoft.Json.JsonProperty("stock_type_list")]
                        [System.Text.Json.Serialization.JsonPropertyName("stock_type_list")]
                        public List<Types.SKUStockType>? SKUStockTypeList { get; set; }
                    }
                }

                /// <summary>
                /// 获取或设置商品库存列表。
                /// </summary>
                [Newtonsoft.Json.JsonProperty("spu_stock_list")]
                [System.Text.Json.Serialization.JsonPropertyName("spu_stock_list")]
                public List<Types.ProductStock>? StockList { get; set; }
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
