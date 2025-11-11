using System.Text;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.MapReduce.Jobs
{
	public class SearchProductJob : IMapReduceJob<string, (string category, int keywordMatch), SearchResult>
	{
		private readonly CSVService _csvService;
		private string _keyword = string.Empty;

		public SearchProductJob(CSVService csvService)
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
			var splitSizeBytes = splitSizeMB * 1024 * 1024; // 10MB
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

		public async Task<List<KeyValuePair<string, (string category, int keywordMatch)>>> Map(DataSplit split)
		{
			var results = new List<KeyValuePair<string, (string category, int keywordMatch)>>();
			var keyword = _keyword.ToLowerInvariant();

			var products = await _csvService.ReadCSVSplit<ProductData>(
				split.FilePath,
				split.StartOffset,
				split.EndOffset,
				columns => new ProductData
				{
					ProductId = columns.Length > 0 ? columns[0] : "",
					ProductName = columns.Length > 1 ? columns[1] : "",
					Category = columns.Length > 2 ? columns[2] : ""
				}
			);

			foreach (var product in products)
			{
				int keywordMatch = 0;

				// Kiểm tra nếu category hoặc tên sản phẩm chứa từ khóa (case-insensitive)
				if (product.Category.ToLowerInvariant().Contains(keyword))
				{
					keywordMatch = 1;
				}
				else if (product.ProductName.ToLowerInvariant().Contains(keyword))
				{
					keywordMatch = 1;
				}

				if (keywordMatch == 1)
				{
					results.Add(new KeyValuePair<string, (string category, int keywordMatch)>(
						product.ProductId,
						(product.Category, keywordMatch)
					));
				}
			}

			return results;
		}

		public async Task<List<SearchResult>> Reduce(List<KeyValuePair<string, (string category, int keywordMatch)>> mappedData)
		{
			var results = new List<SearchResult>();

			// Lọc các sản phẩm có keyword_match == 1
			var matchedProducts = mappedData
				.Where(kv => kv.Value.keywordMatch == 1)
				.GroupBy(kv => kv.Key)
				.Select(g => g.First())
				.ToList();

			// Đọc top_products.csv để sắp xếp theo độ phổ biến
			var topProductsPath = Path.Combine(_csvService.GetDataPath(), "top_products.csv");
			var topProducts = new Dictionary<string, decimal>();

			if (System.IO.File.Exists(topProductsPath))
			{
				var topProductsList = await _csvService.ReadCSV<TopProductResult>(
					topProductsPath,
					columns => new TopProductResult
					{
						ProductId = columns.Length > 0 ? columns[0] : "",
						TotalSales = columns.Length > 3 ? decimal.Parse(columns[3]) : 0
					}
				);

				foreach (var tp in topProductsList)
				{
					topProducts[tp.ProductId] = tp.TotalSales;
				}
			}

			// Sắp xếp theo total_sales và lấy top 20
			var sortedProducts = matchedProducts
				.OrderByDescending(kv => topProducts.GetValueOrDefault(kv.Key, 0))
				.Take(20)
				.ToList();

			// Đọc thông tin sản phẩm đầy đủ
			var productsPath = Path.Combine(_csvService.GetDataPath(), "products.csv");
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

				var productDict = allProducts.ToDictionary(p => p.ProductId);

				foreach (var kv in sortedProducts)
				{
					if (productDict.TryGetValue(kv.Key, out var product))
					{
						string matchReason = product.Category.ToLowerInvariant().Contains(_keyword.ToLowerInvariant())
							? "category" : "product_name";

						results.Add(new SearchResult
						{
							ProductId = product.ProductId,
							ProductCategoryName = product.Category,
							MatchReason = matchReason
						});
					}
				}
			}

			return results;
		}

		public async Task<string> Execute(string inputPath, string outputPath, Dictionary<string, object>? parameters = null)
		{
			if (parameters != null && parameters.ContainsKey("keyword"))
			{
				_keyword = parameters["keyword"].ToString() ?? "";
			}

			// Job sẽ được execute bởi JobTracker
			await Task.CompletedTask;
			return outputPath;
		}
	}
}

