using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.MapReduce.Jobs
{
	public class TopProductsJob : IMapReduceJob<string, decimal, TopProductResult>
	{
		private readonly CSVService _csvService;

		public TopProductsJob(CSVService csvService)
		{
			_csvService = csvService;
		}

		public async Task<List<DataSplit>> CreateSplits(string inputPath, int splitSizeMB = 10)
		{
			var splits = new List<DataSplit>();
			var fullPath = Path.Combine(_csvService.GetDataPath(), inputPath);

			if (!System.IO.File.Exists(fullPath))
			{
				return splits;
			}

			var fileInfo = new FileInfo(fullPath);
			var splitSizeBytes = splitSizeMB * 1024 * 1024;
			long currentOffset = 0;
			int splitIndex = 0;

			while (currentOffset < fileInfo.Length)
			{
				var endOffset = Math.Min(currentOffset + splitSizeBytes, fileInfo.Length);
				
				splits.Add(new DataSplit
				{
					FilePath = fullPath,
					StartOffset = currentOffset,
					EndOffset = endOffset,
					SplitIndex = splitIndex++,
					Size = endOffset - currentOffset
				});

				currentOffset = endOffset;
			}

			return splits;
		}

		public async Task<List<KeyValuePair<string, decimal>>> Map(DataSplit split)
		{
			var results = new List<KeyValuePair<string, decimal>>();

			var orderItems = await _csvService.ReadCSVSplit<OrderItemData>(
				split.FilePath,
				split.StartOffset,
				split.EndOffset,
				columns => new OrderItemData
				{
					ProductId = columns.Length > 1 ? columns[1] : "",
					Price = columns.Length > 2 ? decimal.Parse(columns[2]) : 0
				}
			);

			foreach (var item in orderItems)
			{
				if (!string.IsNullOrEmpty(item.ProductId))
				{
					results.Add(new KeyValuePair<string, decimal>(item.ProductId, item.Price));
				}
			}

			return results;
		}

		public async Task<List<TopProductResult>> Reduce(List<KeyValuePair<string, decimal>> mappedData)
		{
			// Tổng hợp total_sales theo product_id
			var productSales = mappedData
				.GroupBy(kv => kv.Key)
				.Select(g => new
				{
					ProductId = g.Key,
					TotalSales = g.Sum(kv => kv.Value)
				})
				.OrderByDescending(x => x.TotalSales)
				.Take(10)
				.ToList();

			// Đọc thông tin sản phẩm từ products.csv
			var productsPath = Path.Combine(_csvService.GetDataPath(), "products.csv");
			var products = new Dictionary<string, ProductData>();

			if (System.IO.File.Exists(productsPath))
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

			var results = new List<TopProductResult>();
			foreach (var sale in productSales)
			{
				if (products.TryGetValue(sale.ProductId, out var product))
				{
					results.Add(new TopProductResult
					{
						ProductId = sale.ProductId,
						ProductName = product.ProductName,
						Category = product.Category,
						TotalSales = sale.TotalSales
					});
				}
			}

			return results;
		}

		public async Task<string> Execute(string inputPath, string outputPath, Dictionary<string, object>? parameters = null)
		{
			await Task.CompletedTask;
			return outputPath;
		}
	}
}

