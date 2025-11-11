using Microsoft.AspNetCore.Mvc;
using webbanhang.MapReduce;
using webbanhang.MapReduce.Jobs;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TopProductsController : ControllerBase
	{
		private readonly JobTracker _jobTracker;
		private readonly CSVService _csvService;

		public TopProductsController(JobTracker jobTracker, CSVService csvService)
		{
			_jobTracker = jobTracker;
			_csvService = csvService;
		}

		// GET: api/topproducts
		[HttpGet]
		public async Task<ActionResult<List<TopProductResult>>> GetTopProducts([FromQuery] int top = 10)
		{
			try
			{
				// Tạo job
				var job = new TopProductsJob(_csvService);

				// Execute job qua Job Tracker
				var outputPath = await _jobTracker.ExecuteJob(job, "order_items.csv", "top_products.csv", null);

				// Đọc kết quả từ file output
				var fullPath = Path.Combine(_csvService.GetOutputPath(), outputPath);
				if (!System.IO.File.Exists(fullPath))
				{
					return NotFound(new { message = "Không tìm thấy kết quả. Vui lòng chạy job trước." });
				}

				var results = await _csvService.ReadCSV<TopProductResult>(
					fullPath,
					columns => new TopProductResult
					{
						ProductId = columns.Length > 0 ? columns[0] : "",
						ProductName = columns.Length > 1 ? columns[1] : "",
						Category = columns.Length > 2 ? columns[2] : "",
						TotalSales = columns.Length > 3 ? decimal.Parse(columns[3]) : 0
					}
				);

				// Lấy top N
				var topResults = results.Take(top).ToList();

				return Ok(topResults);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy danh sách sản phẩm bán chạy", error = ex.Message });
			}
		}

		// POST: api/topproducts/refresh - Refresh top products data
		[HttpPost("refresh")]
		public async Task<IActionResult> RefreshTopProducts()
		{
			try
			{
				var job = new TopProductsJob(_csvService);
				var outputPath = await _jobTracker.ExecuteJob(job, "order_items.csv", "top_products.csv", null);

				return Ok(new { message = "Đã cập nhật danh sách sản phẩm bán chạy", outputPath });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi refresh dữ liệu", error = ex.Message });
			}
		}
	}
}

