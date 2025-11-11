using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductsController : ControllerBase
	{
		private readonly MongoDBService _mongoDBService;

		public ProductsController(MongoDBService mongoDBService)
		{
			_mongoDBService = mongoDBService;
		}

		// GET: api/products
		[HttpGet]
		public async Task<ActionResult<List<Product>>> GetProducts([FromQuery] string? categoryId = null)
		{
			try
			{
				var filter = categoryId != null
					? Builders<Product>.Filter.Eq(p => p.CategoryId, categoryId)
					: Builders<Product>.Filter.Empty;

				var products = await _mongoDBService.Products.Find(filter).ToListAsync();
				return Ok(products);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy danh sách sản phẩm", error = ex.Message });
			}
		}

		// GET: api/products/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Product>> GetProduct(string id)
		{
			try
			{
				var product = await _mongoDBService.Products.Find(p => p.Id == id).FirstOrDefaultAsync();
				
				if (product == null)
				{
					return NotFound(new { message = "Không tìm thấy sản phẩm" });
				}

				return Ok(product);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy thông tin sản phẩm", error = ex.Message });
			}
		}

		// POST: api/products
		[HttpPost]
		public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
		{
			try
			{
				product.CreatedAt = DateTime.UtcNow;
				product.UpdatedAt = DateTime.UtcNow;
				
				await _mongoDBService.Products.InsertOneAsync(product);
				return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi tạo sản phẩm", error = ex.Message });
			}
		}

		// PUT: api/products/{id}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateProduct(string id, [FromBody] Product product)
		{
			try
			{
				product.Id = id;
				product.UpdatedAt = DateTime.UtcNow;

				var result = await _mongoDBService.Products.ReplaceOneAsync(p => p.Id == id, product);

				if (result.MatchedCount == 0)
				{
					return NotFound(new { message = "Không tìm thấy sản phẩm" });
				}

				return Ok(new { message = "Cập nhật sản phẩm thành công", product });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi cập nhật sản phẩm", error = ex.Message });
			}
		}

		// DELETE: api/products/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProduct(string id)
		{
			try
			{
				var result = await _mongoDBService.Products.DeleteOneAsync(p => p.Id == id);

				if (result.DeletedCount == 0)
				{
					return NotFound(new { message = "Không tìm thấy sản phẩm" });
				}

				return Ok(new { message = "Xóa sản phẩm thành công" });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi xóa sản phẩm", error = ex.Message });
			}
		}
	}
}

