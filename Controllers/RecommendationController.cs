using Microsoft.AspNetCore.Mvc;
using webbanhang.MapReduce;
using webbanhang.MapReduce.Jobs;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class RecommendationController : ControllerBase
	{
		private readonly JobTracker _jobTracker;
		private readonly CSVService _csvService;

		public RecommendationController(JobTracker jobTracker, CSVService csvService)
		{
			_jobTracker = jobTracker;
			_csvService = csvService;
		}

		// GET: api/recommendation/{customerId}
		[HttpGet("{customerId}")]
		public async Task<ActionResult<List<RecommendationResult>>> GetRecommendations(string customerId)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(customerId))
				{
					return BadRequest(new { message = "Customer ID không được để trống" });
				}

				// Kiểm tra file output đã tồn tại chưa
				var outputFileName = $"recommendations/personalized_{customerId}.csv";
				var fullPath = Path.Combine(_csvService.GetOutputPath(), outputFileName);

				// Nếu file chưa tồn tại hoặc cần refresh, chạy job
				if (!System.IO.File.Exists(fullPath))
				{
					var job = new RecommendationJob(_csvService);
					var parameters = new Dictionary<string, object> { { "customerId", customerId } };
					await job.Execute("", outputFileName, parameters);

					await _jobTracker.ExecuteJob(job, "", outputFileName, parameters);
				}

				// Đọc kết quả từ file output
				if (!System.IO.File.Exists(fullPath))
				{
					return NotFound(new { message = "Không tìm thấy gợi ý cho khách hàng này" });
				}

				var results = await _csvService.ReadCSV<RecommendationResult>(
					fullPath,
					columns => new RecommendationResult
					{
						ProductId = columns.Length > 0 ? columns[0] : "",
						ProductName = columns.Length > 1 ? columns[1] : "",
						Category = columns.Length > 2 ? columns[2] : "",
						Score = columns.Length > 3 ? decimal.Parse(columns[3]) : 0,
						Reason = columns.Length > 4 ? columns[4] : ""
					}
				);

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy gợi ý sản phẩm", error = ex.Message });
			}
		}

		// POST: api/recommendation/{customerId}/refresh - Refresh recommendations
		[HttpPost("{customerId}/refresh")]
		public async Task<IActionResult> RefreshRecommendations(string customerId)
		{
			try
			{
				var job = new RecommendationJob(_csvService);
				var outputFileName = $"recommendations/personalized_{customerId}.csv";
				var parameters = new Dictionary<string, object> { { "customerId", customerId } };

				var outputPath = await _jobTracker.ExecuteJob(job, "", outputFileName, parameters);

				return Ok(new { message = "Đã cập nhật gợi ý sản phẩm", outputPath });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi refresh gợi ý", error = ex.Message });
			}
		}
	}
}

