using webbanhang.Models;
using webbanhang.Services;
using webbanhang.MapReduce;

namespace webbanhang.MapReduce.Jobs
{
	public class RecommendationJob : IMapReduceJob<string, MapValueWrapper, RecommendationResult>
	{
		private readonly CSVService _csvService;
		private string _customerId = string.Empty;

		public RecommendationJob(CSVService csvService)
		{
			_csvService = csvService;
		}

		public async Task<List<DataSplit>> CreateSplits(string inputPath, int splitSizeMB = 10)
		{
			// Job này cần đọc nhiều file, nên tạo splits cho từng file
			var splits = new List<DataSplit>();
			var dataPath = _csvService.GetDataPath();

			// Split cho order_items.csv
			var orderItemsPath = Path.Combine(dataPath, "order_items.csv");
			if (System.IO.File.Exists(orderItemsPath))
			{
				splits.AddRange(await CreateSplitsForFile(orderItemsPath, splitSizeMB, "order_items"));
			}

			// Split cho clusters.csv
			var clustersPath = Path.Combine(dataPath, "clusters.csv");
			if (System.IO.File.Exists(clustersPath))
			{
				splits.AddRange(await CreateSplitsForFile(clustersPath, splitSizeMB, "clusters"));
			}

			// Split cho top_products.csv
			var topProductsPath = Path.Combine(dataPath, "top_products.csv");
			if (System.IO.File.Exists(topProductsPath))
			{
				splits.AddRange(await CreateSplitsForFile(topProductsPath, splitSizeMB, "top_products"));
			}

			return splits;
		}

		private async Task<List<DataSplit>> CreateSplitsForFile(string filePath, int splitSizeMB, string fileType)
		{
			var splits = new List<DataSplit>();
			var fileInfo = new FileInfo(filePath);
			var splitSizeBytes = splitSizeMB * 1024 * 1024;
			long currentOffset = 0;
			int splitIndex = 0;

			while (currentOffset < fileInfo.Length)
			{
				var endOffset = Math.Min(currentOffset + splitSizeBytes, fileInfo.Length);
				
				splits.Add(new DataSplit
				{
					FilePath = filePath,
					StartOffset = currentOffset,
					EndOffset = endOffset,
					SplitIndex = splitIndex++,
					Size = endOffset - currentOffset
				});

				currentOffset = endOffset;
			}

			await Task.CompletedTask;
			return splits;
		}

		public async Task<List<KeyValuePair<string, MapValueWrapper>>> Map(DataSplit split)
		{
			var results = new List<KeyValuePair<string, MapValueWrapper>>();
			var fileName = Path.GetFileName(split.FilePath).ToLower();

			if (fileName.Contains("order_items"))
			{
				// Map lịch sử mua: customer_id -> (category, product_id)
				var orderItems = await _csvService.ReadCSVSplit<OrderItemData>(
					split.FilePath,
					split.StartOffset,
					split.EndOffset,
					columns => new OrderItemData
					{
						OrderId = columns.Length > 0 ? columns[0] : "",
						ProductId = columns.Length > 1 ? columns[1] : "",
						Price = columns.Length > 2 ? decimal.Parse(columns[2]) : 0
					}
				);

				// Đọc orders để lấy customer_id
				var ordersPath = Path.Combine(_csvService.GetDataPath(), "orders.csv");
				var orders = new Dictionary<string, OrderData>();

				if (System.IO.File.Exists(ordersPath))
				{
					var allOrders = await _csvService.ReadCSV<OrderData>(
						ordersPath,
						columns => new OrderData
						{
							OrderId = columns.Length > 0 ? columns[0] : "",
							CustomerId = columns.Length > 1 ? columns[1] : ""
						}
					);
					orders = allOrders.ToDictionary(o => o.OrderId);
				}

				// Đọc products để lấy category
				var productsPath = Path.Combine(_csvService.GetDataPath(), "products.csv");
				var products = new Dictionary<string, string>();

				if (System.IO.File.Exists(productsPath))
				{
					var allProducts = await _csvService.ReadCSV<ProductData>(
						productsPath,
						columns => new ProductData
						{
							ProductId = columns.Length > 0 ? columns[0] : "",
							Category = columns.Length > 2 ? columns[2] : ""
						}
					);
					products = allProducts.ToDictionary(p => p.ProductId, p => p.Category);
				}

				foreach (var item in orderItems)
				{
					if (orders.TryGetValue(item.OrderId, out var order) &&
						products.TryGetValue(item.ProductId, out var category))
					{
						var customerId = order.CustomerId;
						results.Add(new KeyValuePair<string, MapValueWrapper>(
							customerId,
							new MapValueWrapper
							{
								Type = "purchase",
								Data = new Dictionary<string, object>
								{
									{ "Category", category },
									{ "ProductId", item.ProductId }
								}
							}
						));
					}
				}
			}
			else if (fileName.Contains("clusters"))
			{
				// Map clusters: customer_id -> cluster_id
				var clusters = await _csvService.ReadCSVSplit<ClusterData>(
					split.FilePath,
					split.StartOffset,
					split.EndOffset,
					columns => new ClusterData
					{
						CustomerId = columns.Length > 0 ? columns[0] : "",
						ClusterId = columns.Length > 1 ? int.Parse(columns[1]) : 0
					}
				);

				foreach (var cluster in clusters)
				{
					results.Add(new KeyValuePair<string, MapValueWrapper>(
						cluster.CustomerId,
						new MapValueWrapper
						{
							Type = "cluster",
							Data = new Dictionary<string, object>
							{
								{ "ClusterId", cluster.ClusterId }
							}
						}
					));
				}
			}
			else if (fileName.Contains("top_products"))
			{
				// Map top products: product_id -> (total_sales, category)
				var topProducts = await _csvService.ReadCSVSplit<TopProductResult>(
					split.FilePath,
					split.StartOffset,
					split.EndOffset,
					columns => new TopProductResult
					{
						ProductId = columns.Length > 0 ? columns[0] : "",
						TotalSales = columns.Length > 3 ? decimal.Parse(columns[3]) : 0,
						Category = columns.Length > 2 ? columns[2] : ""
					}
				);

				foreach (var product in topProducts)
				{
					results.Add(new KeyValuePair<string, MapValueWrapper>(
						product.ProductId,
						new MapValueWrapper
						{
							Type = "top_product",
							Data = new Dictionary<string, object>
							{
								{ "TotalSales", product.TotalSales },
								{ "Category", product.Category }
							}
						}
					));
				}
			}

			return results;
		}

		public async Task<List<RecommendationResult>> Reduce(List<KeyValuePair<string, MapValueWrapper>> mappedData)
		{
			var results = new List<RecommendationResult>();

			// Nhóm dữ liệu theo customer_id
			var customerData = mappedData
				.Where(kv => kv.Key == _customerId)
				.GroupBy(kv => kv.Key)
				.FirstOrDefault();

			if (customerData == null)
			{
				return results;
			}

			int clusterId = 0;
			var purchasedCategories = new HashSet<string>();
			var purchasedProducts = new HashSet<string>();

			// Phân loại dữ liệu
			foreach (var kv in customerData)
			{
				var value = kv.Value;

				if (value.Type == "cluster")
				{
					if (value.Data.TryGetValue("ClusterId", out var clusterIdObj))
					{
						clusterId = Convert.ToInt32(clusterIdObj);
					}
				}
				else if (value.Type == "purchase")
				{
					if (value.Data.TryGetValue("Category", out var categoryObj))
					{
						var category = categoryObj?.ToString();
						if (!string.IsNullOrEmpty(category))
						{
							purchasedCategories.Add(category);
						}
					}
					
					if (value.Data.TryGetValue("ProductId", out var productIdObj))
					{
						var productId = productIdObj?.ToString();
						if (!string.IsNullOrEmpty(productId))
						{
							purchasedProducts.Add(productId);
						}
					}
				}
			}

			// Lấy top products (từ tất cả mapped data, không chỉ customer)
			var topProductsInCluster = mappedData
				.Where(kv => kv.Value.Type == "top_product")
				.Select(kv => new
				{
					ProductId = kv.Key,
					TotalSales = Convert.ToDecimal(kv.Value.Data.GetValueOrDefault("TotalSales", 0m)),
					Category = kv.Value.Data.GetValueOrDefault("Category", "").ToString() ?? ""
				})
				.OrderByDescending(x => x.TotalSales)
				.ToList();

			// Xếp hạng gợi ý
			var recommendations = new List<(string ProductId, string Category, decimal Score, string Reason)>();

			foreach (var product in topProductsInCluster)
			{
				if (purchasedProducts.Contains(product.ProductId))
					continue; // Loại bỏ sản phẩm đã mua

				decimal score = product.TotalSales;
				string reason = "top_sales_in_cluster";

				// Ưu tiên sản phẩm thuộc category đã mua
				if (purchasedCategories.Contains(product.Category))
				{
					score *= 2; // Tăng điểm
					reason = "category_match_and_top_sales";
				}

				recommendations.Add((product.ProductId, product.Category, score, reason));
			}

			// Sắp xếp và lấy top 5
			var top5 = recommendations
				.OrderByDescending(r => r.Score)
				.Take(5)
				.ToList();

			// Đọc thông tin sản phẩm đầy đủ
			var productsPath = Path.Combine(_csvService.GetDataPath(), "products.csv");
			var products = new Dictionary<string, ProductData>();

			if (File.Exists(productsPath))
			{
				var allProducts = await _csvService.ReadCSV<ProductData>(
					productsPath,
					columns => new ProductData
					{
						ProductId = columns.Length > 0 ? columns[0] : "",
						ProductName = columns.Length > 1 ? columns[1] : "",
						Category = columns.Length > 2 ? columns[2] : ""
					}
				);
				products = allProducts.ToDictionary(p => p.ProductId);
			}

			foreach (var rec in top5)
			{
				if (products.TryGetValue(rec.ProductId, out var product))
				{
					results.Add(new RecommendationResult
					{
						ProductId = rec.ProductId,
						ProductName = product.ProductName,
						Category = rec.Category,
						Score = rec.Score,
						Reason = rec.Reason
					});
				}
			}

			return results;
		}

		public async Task<string> Execute(string inputPath, string outputPath, Dictionary<string, object>? parameters = null)
		{
			if (parameters != null && parameters.ContainsKey("customerId"))
			{
				_customerId = parameters["customerId"].ToString() ?? "";
			}

			await Task.CompletedTask;
			return outputPath;
		}
	}
}

