using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace webbanhang.Models
{
	public class Product
	{
		[BsonId]
		[BsonRepresentation(BsonType.ObjectId)]
		public string? Id { get; set; }

		[BsonElement("name")]
		public string Name { get; set; } = string.Empty;

		[BsonElement("description")]
		public string Description { get; set; } = string.Empty;

		[BsonElement("price")]
		public decimal Price { get; set; }

		[BsonElement("categoryId")]
		[BsonRepresentation(BsonType.ObjectId)]
		public string? CategoryId { get; set; }

		[BsonElement("stock")]
		public int Stock { get; set; }

		[BsonElement("imageUrl")]
		public string? ImageUrl { get; set; }

		[BsonElement("brand")]
		public string? Brand { get; set; } // Thương hiệu mỹ phẩm

		[BsonElement("volume")]
		public string? Volume { get; set; } // Dung tích (ví dụ: "30ml", "50g")

		[BsonElement("skinType")]
		public List<string>? SkinType { get; set; } // Loại da phù hợp (ví dụ: ["da dầu", "da khô", "da nhạy cảm"])

		[BsonElement("expiryDate")]
		public DateTime? ExpiryDate { get; set; } // Hạn sử dụng

		[BsonElement("origin")]
		public string? Origin { get; set; } // Xuất xứ

		[BsonElement("ingredients")]
		public List<string>? Ingredients { get; set; } // Thành phần chính

		[BsonElement("rating")]
		public decimal Rating { get; set; } = 0; // Đánh giá trung bình (0-5)

		[BsonElement("reviewCount")]
		public int ReviewCount { get; set; } = 0; // Số lượng đánh giá

		[BsonElement("createdAt")]
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		[BsonElement("updatedAt")]
		public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
	}
}

