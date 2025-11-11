using Microsoft.AspNetCore.Mvc;
using webbanhang.Models;
using webbanhang.Services;
using MongoDB.Driver;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class OrdersController : ControllerBase
	{
		private readonly MongoDBService _mongoDBService;

		public OrdersController(MongoDBService mongoDBService)
		{
			_mongoDBService = mongoDBService;
		}

		// GET: api/orders
		[HttpGet]
		public async Task<ActionResult<List<Order>>> GetOrders([FromQuery] string? userId = null)
		{
			try
			{
				var filter = userId != null
					? Builders<Order>.Filter.Eq(o => o.UserId, userId)
					: Builders<Order>.Filter.Empty;

				var orders = await _mongoDBService.Orders.Find(filter).SortByDescending(o => o.CreatedAt).ToListAsync();
				return Ok(orders);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy danh sách đơn hàng", error = ex.Message });
			}
		}

		// GET: api/orders/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Order>> GetOrder(string id)
		{
			try
			{
				var order = await _mongoDBService.Orders.Find(o => o.Id == id).FirstOrDefaultAsync();
				
				if (order == null)
				{
					return NotFound(new { message = "Không tìm thấy đơn hàng" });
				}

				return Ok(order);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy thông tin đơn hàng", error = ex.Message });
			}
		}

		// POST: api/orders
		[HttpPost]
		public async Task<ActionResult<Order>> CreateOrder([FromBody] Order order)
		{
			try
			{
				// Validate và tính tổng tiền
				order.TotalAmount = order.Items.Sum(item => item.Price * item.Quantity);
				
				// Kiểm tra tồn kho
				foreach (var item in order.Items)
				{
					var product = await _mongoDBService.Products.Find(p => p.Id == item.ProductId).FirstOrDefaultAsync();
					if (product == null)
					{
						return BadRequest(new { message = $"Sản phẩm {item.ProductId} không tồn tại" });
					}
					if (product.Stock < item.Quantity)
					{
						return BadRequest(new { message = $"Sản phẩm {product.Name} không đủ tồn kho" });
					}
					
					// Cập nhật thông tin sản phẩm trong order item
					item.ProductName = product.Name;
				}

				order.CreatedAt = DateTime.UtcNow;
				order.UpdatedAt = DateTime.UtcNow;
				
				await _mongoDBService.Orders.InsertOneAsync(order);

				// Cập nhật tồn kho
				foreach (var item in order.Items)
				{
					var update = Builders<Product>.Update.Inc(p => p.Stock, -item.Quantity);
					await _mongoDBService.Products.UpdateOneAsync(p => p.Id == item.ProductId, update);
				}

				return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi tạo đơn hàng", error = ex.Message });
			}
		}

		// PUT: api/orders/{id}/status
		[HttpPut("{id}/status")]
		public async Task<IActionResult> UpdateOrderStatus(string id, [FromBody] UpdateOrderStatusRequest request)
		{
			try
			{
				var update = Builders<Order>.Update
					.Set(o => o.Status, request.Status)
					.Set(o => o.UpdatedAt, DateTime.UtcNow);

				var result = await _mongoDBService.Orders.UpdateOneAsync(o => o.Id == id, update);

				if (result.MatchedCount == 0)
				{
					return NotFound(new { message = "Không tìm thấy đơn hàng" });
				}

				return Ok(new { message = "Cập nhật trạng thái đơn hàng thành công" });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi cập nhật trạng thái đơn hàng", error = ex.Message });
			}
		}

		// DELETE: api/orders/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteOrder(string id)
		{
			try
			{
				var order = await _mongoDBService.Orders.Find(o => o.Id == id).FirstOrDefaultAsync();
				
				if (order == null)
				{
					return NotFound(new { message = "Không tìm thấy đơn hàng" });
				}

				// Hoàn lại tồn kho nếu đơn hàng bị hủy
				if (order.Status != "Cancelled")
				{
					foreach (var item in order.Items)
					{
						var update = Builders<Product>.Update.Inc(p => p.Stock, item.Quantity);
						await _mongoDBService.Products.UpdateOneAsync(p => p.Id == item.ProductId, update);
					}
				}

				var result = await _mongoDBService.Orders.DeleteOneAsync(o => o.Id == id);
				return Ok(new { message = "Xóa đơn hàng thành công" });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi xóa đơn hàng", error = ex.Message });
			}
		}
	}

	public class UpdateOrderStatusRequest
	{
		public string Status { get; set; } = string.Empty;
	}
}

