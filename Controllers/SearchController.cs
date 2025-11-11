using Microsoft.AspNetCore.Mvc;
using webbanhang.MapReduce;
using webbanhang.MapReduce.Jobs;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class SearchController : ControllerBase
	{
		private readonly JobTracker _jobTracker;
		private readonly CSVService _csvService;

		public SearchController(JobTracker jobTracker, CSVService csvService)
		{
			_jobTracker = jobTracker;
			_csvService = csvService;
		}

		// GET: api/search?keyword=laptop
		[HttpGet]
		public async Task<ActionResult<List<SearchResult>>> SearchProducts([FromQuery] string keyword)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(keyword))
				{
					return BadRequest(new { message = "Từ khóa tìm kiếm không được để trống" });
				}

				// Tạo job
				var job = new SearchProductJob(_csvService);
				var parameters = new Dictionary<string, object> { { "keyword", keyword } };
				await job.Execute("products.csv", $"search_results_{keyword}.csv", parameters);

				// Execute job qua Job Tracker
				var outputPath = await _jobTracker.ExecuteJob(job, "products.csv", $"search_results_{keyword}.csv", parameters);

				// Đọc kết quả từ file output
				var fullPath = Path.Combine(_csvService.GetOutputPath(), outputPath);
				if (!System.IO.File.Exists(fullPath))
				{
					return NotFound(new { message = "Không tìm thấy kết quả" });
				}

				var results = await _csvService.ReadCSV<SearchResult>(
					fullPath,
					columns => new SearchResult
					{
						ProductId = columns.Length > 0 ? columns[0] : "",
						ProductCategoryName = columns.Length > 1 ? columns[1] : "",
						MatchReason = columns.Length > 2 ? columns[2] : ""
					}
				);

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi tìm kiếm sản phẩm", error = ex.Message });
			}
		}
	}
}

