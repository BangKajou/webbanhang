using MongoDB.Driver;
using webbanhang.Models;

namespace webbanhang.Services
{
	public class MongoDBService
	{
		private readonly IMongoDatabase _database;

		public MongoDBService(IConfiguration configuration)
		{
			var connectionString = configuration["MongoDB:ConnectionString"];
			var databaseName = configuration["MongoDB:DatabaseName"];

			var client = new MongoClient(connectionString);
			_database = client.GetDatabase(databaseName);
		}

		public IMongoCollection<Product> Products => _database.GetCollection<Product>("products");
		public IMongoCollection<Category> Categories => _database.GetCollection<Category>("categories");
		public IMongoCollection<Order> Orders => _database.GetCollection<Order>("orders");
		public IMongoCollection<User> Users => _database.GetCollection<User>("users");
	}
}

