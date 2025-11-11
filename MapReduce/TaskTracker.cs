using webbanhang.Services;

namespace webbanhang.MapReduce
{
	public class TaskTracker
	{
		private readonly int _trackerId;
		private readonly CSVService _csvService;

		public TaskTracker(int trackerId, CSVService csvService)
		{
			_trackerId = trackerId;
			_csvService = csvService;
		}

		public async Task<List<KeyValuePair<TKey, TValue>>> ExecuteMap<TKey, TValue, TResult>(
			IMapReduceJob<TKey, TValue, TResult> job,
			DataSplit split)
		{
			// Simulate Map phase
			return await job.Map(split);
		}

		public async Task<List<TResult>> ExecuteReduce<TKey, TValue, TResult>(
			IMapReduceJob<TKey, TValue, TResult> job,
			List<KeyValuePair<TKey, TValue>> mappedData)
		{
			// Simulate Reduce phase
			return await job.Reduce(mappedData);
		}
	}
}

