using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using webbanhang.Models;
using webbanhang.Services;

namespace webbanhang.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CategoriesController : ControllerBase
	{
		private readonly MongoDBService _mongoDBService;

		public CategoriesController(MongoDBService mongoDBService)
		{
			_mongoDBService = mongoDBService;
		}

		// GET: api/categories
		[HttpGet]
		public async Task<ActionResult<List<Category>>> GetCategories()
		{
			try
			{
				var categories = await _mongoDBService.Categories.Find(_ => true).ToListAsync();
				return Ok(categories);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy danh sách danh mục", error = ex.Message });
			}
		}

		// GET: api/categories/{id}
		[HttpGet("{id}")]
		public async Task<ActionResult<Category>> GetCategory(string id)
		{
			try
			{
				var category = await _mongoDBService.Categories.Find(c => c.Id == id).FirstOrDefaultAsync();
				
				if (category == null)
				{
					return NotFound(new { message = "Không tìm thấy danh mục" });
				}

				return Ok(category);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi lấy thông tin danh mục", error = ex.Message });
			}
		}

		// POST: api/categories
		[HttpPost]
		public async Task<ActionResult<Category>> CreateCategory([FromBody] Category category)
		{
			try
			{
				category.CreatedAt = DateTime.UtcNow;
				await _mongoDBService.Categories.InsertOneAsync(category);
				return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi tạo danh mục", error = ex.Message });
			}
		}

		// PUT: api/categories/{id}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateCategory(string id, [FromBody] Category category)
		{
			try
			{
				category.Id = id;

				var result = await _mongoDBService.Categories.ReplaceOneAsync(c => c.Id == id, category);

				if (result.MatchedCount == 0)
				{
					return NotFound(new { message = "Không tìm thấy danh mục" });
				}

				return Ok(new { message = "Cập nhật danh mục thành công", category });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi cập nhật danh mục", error = ex.Message });
			}
		}

		// DELETE: api/categories/{id}
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteCategory(string id)
		{
			try
			{
				var result = await _mongoDBService.Categories.DeleteOneAsync(c => c.Id == id);

				if (result.DeletedCount == 0)
				{
					return NotFound(new { message = "Không tìm thấy danh mục" });
				}

				return Ok(new { message = "Xóa danh mục thành công" });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = "Lỗi khi xóa danh mục", error = ex.Message });
			}
		}
	}
}

