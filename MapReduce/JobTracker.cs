using webbanhang.Services;

namespace webbanhang.MapReduce
{
	public class JobTracker
	{
		private readonly List<TaskTracker> _taskTrackers;
		private readonly CSVService _csvService;
		private readonly MongoDBService _mongoDBService;

		public JobTracker(CSVService csvService, MongoDBService mongoDBService)
		{
			_csvService = csvService;
			_mongoDBService = mongoDBService;
			_taskTrackers = new List<TaskTracker>();
			
			// Khởi tạo 2 Task Tracker
			_taskTrackers.Add(new TaskTracker(1, _csvService));
			_taskTrackers.Add(new TaskTracker(2, _csvService));
		}

		public async Task<string> ExecuteJob<TKey, TValue, TResult>(
			IMapReduceJob<TKey, TValue, TResult> job,
			string inputPath,
			string outputPath,
			Dictionary<string, object>? parameters = null)
		{
			// Bước 1: Tạo splits
			var splits = await job.CreateSplits(inputPath);

			// Bước 2: Phân phối splits cho các Task Tracker (Map phase)
			var mapTasks = new List<Task<List<KeyValuePair<TKey, TValue>>>>();
			var regionData = new Dictionary<int, List<KeyValuePair<TKey, TValue>>>();

			for (int i = 0; i < splits.Count; i++)
			{
				var split = splits[i];
				var taskTracker = _taskTrackers[i % _taskTrackers.Count];
				var regionId = (i % _taskTrackers.Count) + 1; // M1, M2, M3, M4, M5

				var mapTask = taskTracker.ExecuteMap(job, split);
				mapTasks.Add(mapTask);
			}

			// Chờ tất cả Map tasks hoàn thành
			var mapResults = await Task.WhenAll(mapTasks);

			// Gom dữ liệu từ các Region
			for (int i = 0; i < mapResults.Length; i++)
			{
				var regionId = (i % _taskTrackers.Count) + 1;
				if (!regionData.ContainsKey(regionId))
				{
					regionData[regionId] = new List<KeyValuePair<TKey, TValue>>();
				}
				regionData[regionId].AddRange(mapResults[i]);
			}

			// Bước 3: Gom tất cả dữ liệu từ các region lại với nhau
			var allMappedData = regionData.Values.SelectMany(r => r).ToList();

			// Bước 4: Reduce phase (chỉ 1 lần reduce cho tất cả dữ liệu)
			var finalResults = await job.Reduce(allMappedData);

			// Lưu kết quả vào file CSV (DFS simulation)
			await _csvService.WriteResultsToCSV(finalResults, outputPath);

			return outputPath;
		}
	}
}

