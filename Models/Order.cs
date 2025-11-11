using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace webbanhang.Models
{
	public class Order
	{
		[BsonId]
		[BsonRepresentation(BsonType.ObjectId)]
		public string? Id { get; set; }

		[BsonElement("userId")]
		[BsonRepresentation(BsonType.ObjectId)]
		public string? UserId { get; set; }

		[BsonElement("items")]
		public List<OrderItem> Items { get; set; } = new();

		[BsonElement("totalAmount")]
		public decimal TotalAmount { get; set; }

		[BsonElement("status")]
		public string Status { get; set; } = "Pending"; // Pending, Processing, Shipped, Delivered, Cancelled

		[BsonElement("shippingAddress")]
		public string ShippingAddress { get; set; } = string.Empty;

		[BsonElement("createdAt")]
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

		[BsonElement("updatedAt")]
		public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
	}

	public class OrderItem
	{
		[BsonElement("productId")]
		[BsonRepresentation(BsonType.ObjectId)]
		public string ProductId { get; set; } = string.Empty;

		[BsonElement("productName")]
		public string ProductName { get; set; } = string.Empty;

		[BsonElement("quantity")]
		public int Quantity { get; set; }

		[BsonElement("price")]
		public decimal Price { get; set; }
	}
}

