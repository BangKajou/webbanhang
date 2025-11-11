using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace webbanhang.Models
{
	public class User
	{
		[BsonId]
		[BsonRepresentation(BsonType.ObjectId)]
		public string? Id { get; set; }

		[BsonElement("username")]
		public string Username { get; set; } = string.Empty;

		[BsonElement("email")]
		public string Email { get; set; } = string.Empty;

		[BsonElement("passwordHash")]
		public string PasswordHash { get; set; } = string.Empty;

		[BsonElement("fullName")]
		public string FullName { get; set; } = string.Empty;

		[BsonElement("phone")]
		public string? Phone { get; set; }

		[BsonElement("address")]
		public string? Address { get; set; }

		[BsonElement("role")]
		public string Role { get; set; } = "Customer"; // Customer, Admin

		[BsonElement("createdAt")]
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}

