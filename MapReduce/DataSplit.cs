namespace webbanhang.MapReduce
{
	public class DataSplit
	{
		public string FilePath { get; set; } = string.Empty;
		public long StartOffset { get; set; }
		public long EndOffset { get; set; }
		public int SplitIndex { get; set; }
		public long Size { get; set; } // in bytes
	}
}

