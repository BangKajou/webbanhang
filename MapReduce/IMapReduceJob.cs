namespace webbanhang.MapReduce
{
	public interface IMapReduceJob<TKey, TValue, TResult>
	{
		Task<List<DataSplit>> CreateSplits(string inputPath, int splitSizeMB = 10);
		Task<List<KeyValuePair<TKey, TValue>>> Map(DataSplit split);
		Task<List<TResult>> Reduce(List<KeyValuePair<TKey, TValue>> mappedData);
		Task<string> Execute(string inputPath, string outputPath, Dictionary<string, object>? parameters = null);
	}
}

