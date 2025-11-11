using System.Globalization;
using System.Text;

namespace webbanhang.Services
{
	public class CSVService
	{
		private readonly string _dataPath;
		private readonly string _outputPath;

		public CSVService(IConfiguration configuration)
		{
			_dataPath = configuration["DataPath"] ?? "Data";
			_outputPath = configuration["OutputPath"] ?? "Data/Output";
			
			// Tạo thư mục nếu chưa có
			if (!Directory.Exists(_dataPath))
			{
				Directory.CreateDirectory(_dataPath);
			}
			if (!Directory.Exists(_outputPath))
			{
				Directory.CreateDirectory(_outputPath);
			}
			if (!Directory.Exists(Path.Combine(_outputPath, "recommendations")))
			{
				Directory.CreateDirectory(Path.Combine(_outputPath, "recommendations"));
			}
		}

		public async Task<List<T>> ReadCSV<T>(string filePath, Func<string[], T> mapper)
		{
			var results = new List<T>();
			
			if (!System.IO.File.Exists(filePath))
			{
				return results;
			}

			var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);
			
			// Bỏ qua header
			for (int i = 1; i < lines.Length; i++)
			{
				if (string.IsNullOrWhiteSpace(lines[i])) continue;
				
				var columns = ParseCSVLine(lines[i]);
				if (columns.Length > 0)
				{
					try
					{
						results.Add(mapper(columns));
					}
					catch
					{
						// Skip invalid rows
					}
				}
			}

			return results;
		}

		public async Task<List<T>> ReadCSVSplit<T>(string filePath, long startOffset, long endOffset, Func<string[], T> mapper)
		{
			var results = new List<T>();
			
			if (!System.IO.File.Exists(filePath))
			{
				return results;
			}

			using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
			using var reader = new StreamReader(fileStream, Encoding.UTF8);
			
			fileStream.Seek(startOffset, SeekOrigin.Begin);
			
			// Đọc đến dòng đầu tiên hoàn chỉnh
			if (startOffset > 0)
			{
				reader.ReadLine(); // Bỏ dòng không hoàn chỉnh
			}

			long currentPosition = startOffset;
			string? line;
			bool isFirstLine = true;

			while ((line = await reader.ReadLineAsync()) != null)
			{
				currentPosition += Encoding.UTF8.GetByteCount(line) + 1; // +1 for newline
				
				if (currentPosition > endOffset)
					break;

				if (isFirstLine)
				{
					isFirstLine = false;
					continue; // Skip header
				}

				if (string.IsNullOrWhiteSpace(line)) continue;

				var columns = ParseCSVLine(line);
				if (columns.Length > 0)
				{
					try
					{
						results.Add(mapper(columns));
					}
					catch
					{
						// Skip invalid rows
					}
				}
			}

			return results;
		}

		public async Task WriteResultsToCSV<T>(List<T> results, string outputPath)
		{
			var fullPath = Path.Combine(_outputPath, outputPath);
			var directory = Path.GetDirectoryName(fullPath);
			
			if (directory != null && !Directory.Exists(directory))
			{
				Directory.CreateDirectory(directory);
			}

			// Convert objects to CSV rows
			var csvLines = new List<string>();
			
			if (results.Count > 0)
			{
				// Get header from first object
				var header = GetCSVHeader(results[0]!);
				csvLines.Add(header);

				foreach (var result in results)
				{
					csvLines.Add(GetCSVRow(result!));
				}
			}

			await File.WriteAllLinesAsync(fullPath, csvLines, Encoding.UTF8);
		}

		private string[] ParseCSVLine(string line)
		{
			var columns = new List<string>();
			var currentColumn = new StringBuilder();
			bool inQuotes = false;

			foreach (char c in line)
			{
				if (c == '"')
				{
					inQuotes = !inQuotes;
				}
				else if (c == ',' && !inQuotes)
				{
					columns.Add(currentColumn.ToString().Trim());
					currentColumn.Clear();
				}
				else
				{
					currentColumn.Append(c);
				}
			}
			columns.Add(currentColumn.ToString().Trim());

			return columns.ToArray();
		}

		private string GetCSVHeader(object obj)
		{
			var properties = obj.GetType().GetProperties();
			return string.Join(",", properties.Select(p => p.Name));
		}

		private string GetCSVRow(object obj)
		{
			var properties = obj.GetType().GetProperties();
			var values = properties.Select(p =>
			{
				var value = p.GetValue(obj);
				if (value == null) return "";
				
				var str = value.ToString() ?? "";
				// Escape commas and quotes
				if (str.Contains(',') || str.Contains('"') || str.Contains('\n'))
				{
					str = "\"" + str.Replace("\"", "\"\"") + "\"";
				}
				return str;
			});
			
			return string.Join(",", values);
		}

		public string GetDataPath() => _dataPath;
		public string GetOutputPath() => _outputPath;
	}
}

