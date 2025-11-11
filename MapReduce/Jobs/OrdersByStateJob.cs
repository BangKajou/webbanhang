using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.MapReduce.Jobs
{
	public class OrdersByStateJob : IMapReduceJob<string, int, OrdersByStateResult>
	{
		private readonly CSVService _csvService;

		public OrdersByStateJob(CSVService csvService)
		{
			_csvService = csvService;
		}

		public async Task<List<DataSplit>> CreateSplits(string inputPath, int splitSizeMB = 64)
		{
			var splits = new List<DataSplit>();
			var dataPath = _csvService.GetDataPath();

			// Tạo splits cho orders.csv
			var ordersPath = Path.Combine(dataPath, "orders.csv");
			if (System.IO.File.Exists(ordersPath))
			{
				var fileInfo = new FileInfo(ordersPath);
				var splitSizeBytes = splitSizeMB * 1024 * 1024; // 64MB
				long currentOffset = 0;
				int splitIndex = 0;

				while (currentOffset < fileInfo.Length)
				{
					var endOffset = Math.Min(currentOffset + splitSizeBytes, fileInfo.Length);
					
					splits.Add(new DataSplit
					{
						FilePath = ordersPath,
						StartOffset = currentOffset,
						EndOffset = endOffset,
						SplitIndex = splitIndex++,
						Size = endOffset - currentOffset
					});

					currentOffset = endOffset;
				}
			}

			return splits;
		}

		public async Task<List<KeyValuePair<string, int>>> Map(DataSplit split)
		{
			var results = new List<KeyValuePair<string, int>>();

			// Đọc orders từ split
			var orders = await _csvService.ReadCSVSplit<OrderData>(
				split.FilePath,
				split.StartOffset,
				split.EndOffset,
				columns => new OrderData
				{
					OrderId = columns.Length > 0 ? columns[0] : "",
					CustomerId = columns.Length > 1 ? columns[1] : ""
				}
			);

			// Đọc customers để lấy customer_state
			var customersPath = Path.Combine(_csvService.GetDataPath(), "customers.csv");
			var customers = new Dictionary<string, string>();

			if (System.IO.File.Exists(customersPath))
			{
				var allCustomers = await _csvService.ReadCSV<CustomerData>(
					customersPath,
					columns => new CustomerData
					{
						CustomerId = columns.Length > 0 ? columns[0] : "",
						CustomerState = columns.Length > 1 ? columns[1] : ""
					}
				);
				customers = allCustomers.ToDictionary(c => c.CustomerId, c => c.CustomerState);
			}

			// Map: customer_state -> 1
			foreach (var order in orders)
			{
				if (customers.TryGetValue(order.CustomerId, out var state))
				{
					results.Add(new KeyValuePair<string, int>(state, 1));
				}
			}

			return results;
		}

		public async Task<List<OrdersByStateResult>> Reduce(List<KeyValuePair<string, int>> mappedData)
		{
			// Tổng hợp: total_orders = SUM(1) theo từng customer_state
			var stateOrders = mappedData
				.GroupBy(kv => kv.Key)
				.Select(g => new OrdersByStateResult
				{
					State = g.Key,
					TotalOrders = g.Sum(kv => kv.Value)
				})
				.OrderByDescending(x => x.TotalOrders)
				.ToList();

			await Task.CompletedTask;
			return stateOrders;
		}

		public async Task<string> Execute(string inputPath, string outputPath, Dictionary<string, object>? parameters = null)
		{
			await Task.CompletedTask;
			return outputPath;
		}
	}
}

