namespace webbanhang.Models
{
	// Models cho dữ liệu CSV
	public class ProductData
	{
		public string ProductId { get; set; } = string.Empty;
		public string ProductName { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
	}

	public class OrderItemData
	{
		public string OrderId { get; set; } = string.Empty;
		public string ProductId { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public int Quantity { get; set; } = 1;
	}

	public class OrderData
	{
		public string OrderId { get; set; } = string.Empty;
		public string CustomerId { get; set; } = string.Empty;
	}

	public class CustomerData
	{
		public string CustomerId { get; set; } = string.Empty;
		public string CustomerState { get; set; } = string.Empty;
	}

	public class ClusterData
	{
		public string CustomerId { get; set; } = string.Empty;
		public int ClusterId { get; set; }
	}

	// Result models
	public class SearchResult
	{
		public string ProductId { get; set; } = string.Empty;
		public string ProductCategoryName { get; set; } = string.Empty;
		public string MatchReason { get; set; } = string.Empty;
	}

	public class TopProductResult
	{
		public string ProductId { get; set; } = string.Empty;
		public string ProductName { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public decimal TotalSales { get; set; }
	}

	public class RecommendationResult
	{
		public string ProductId { get; set; } = string.Empty;
		public string ProductName { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public decimal Score { get; set; }
		public string Reason { get; set; } = string.Empty;
	}

	public class OrdersByStateResult
	{
		public string State { get; set; } = string.Empty;
		public int TotalOrders { get; set; }
	}
}

