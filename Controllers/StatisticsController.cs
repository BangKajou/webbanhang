using Microsoft.AspNetCore.Mvc;
using webbanhang.MapReduce;
using webbanhang.MapReduce.Jobs;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class StatisticsController : ControllerBase
	{
		private readonly JobTracker _jobTracker;
		private readonly CSVService _csvService;

		public StatisticsController(JobTracker jobTracker, CSVService csvService)
		{
			_jobTracker = jobTracker;
			_csvService = csvService;
		}

		// GET: api/statistics/orders-by-state
		[HttpGet("orders-by-state")]
		public async Task<ActionResult<List<OrdersByStateResult>>> GetOrdersByState()
		{
			try
			{
				// Kiểm tra file output đã tồn tại chưa
				var outputFileName = "orders_by_state.csv";
				var fullPath = Path.Combine(_csvService.GetOutputPath(), outputFileName);

				// Nếu file chưa tồn tại, chạy job
				if (!System.IO.File.Exists(fullPath))
				{
					var job = new OrdersByStateJob(_csvService);
					var outputPath = await _jobTracker.ExecuteJob(job, "orders.csv", outputFileName, null);
				}

				// Đọc kết quả từ file output
				if (!System.IO.File.Exists(fullPath))
				{
					return NotFound(new { message = "Không tìm thấy dữ liệu thống kê" });
				}

				var results = await _csvService.ReadCSV<OrdersByStateResult>(
					fullPath,
					columns => new OrdersByStateResult
					{
						State = columns.Length > 0 ? columns[0] : "",
						TotalOrders = columns.Length > 1 ? int.Parse(columns[1]) : 0
					}
				);

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy thống kê đơn hàng theo tỉnh/thành phố", error = ex.Message });
			}
		}

		// POST: api/statistics/orders-by-state/refresh - Refresh statistics
		[HttpPost("orders-by-state/refresh")]
		public async Task<IActionResult> RefreshOrdersByState()
		{
			try
			{
				var job = new OrdersByStateJob(_csvService);
				var outputPath = await _jobTracker.ExecuteJob(job, "orders.csv", "orders_by_state.csv", null);

				return Ok(new { message = "Đã cập nhật thống kê đơn hàng theo tỉnh/thành phố", outputPath });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi refresh thống kê", error = ex.Message });
			}
		}
	}
}

