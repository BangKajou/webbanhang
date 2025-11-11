# Hướng dẫn định dạng dữ liệu CSV

## Cấu trúc thư mục

```
webbanhang/
├── Data/                    # Thư mục chứa dữ liệu CSV đầu vào
│   ├── products.csv
│   ├── order_items.csv
│   ├── orders.csv
│   ├── customers.csv
│   └── clusters.csv
└── Data/Output/             # Thư mục chứa kết quả MapReduce
    ├── search_results_*.csv
    ├── top_products.csv
    ├── orders_by_state.csv
    └── recommendations/
        └── personalized_*.csv
```

## 1. products.csv

**Cấu trúc:**
```csv
product_id,product_name,category
prod_001,Kem dưỡng ẩm La Roche-Posay,kem_duong_da
prod_002,Serum Vitamin C The Ordinary,serum
prod_003,Son môi MAC Ruby Woo,son_moi
prod_004,Kem chống nắng Anessa,kem_chong_nang
prod_005,Toner Hada Labo,toner
```

**Cột:**
- `product_id` (string): Mã sản phẩm
- `product_name` (string): Tên sản phẩm mỹ phẩm
- `category` (string): Danh mục mỹ phẩm (ví dụ: kem_duong_da, serum, son_moi, kem_chong_nang, toner, mat_na, etc.)

## 2. order_items.csv

**Cấu trúc:**
```csv
order_id,product_id,price
order_001,prod_001,25000000
order_001,prod_002,35000000
order_002,prod_003,500000
```

**Cột:**
- `order_id` (string): Mã đơn hàng
- `product_id` (string): Mã sản phẩm
- `price` (decimal): Giá sản phẩm

## 3. orders.csv

**Cấu trúc:**
```csv
order_id,customer_id
order_001,customer_001
order_002,customer_002
order_003,customer_001
```

**Cột:**
- `order_id` (string): Mã đơn hàng
- `customer_id` (string): Mã khách hàng

## 4. customers.csv

**Cấu trúc:**
```csv
customer_id,customer_state
customer_001,SP
customer_002,RJ
customer_003,MG
```

**Cột:**
- `customer_id` (string): Mã khách hàng
- `customer_state` (string): Tỉnh/thành phố (mã 2 ký tự)

## 5. clusters.csv

**Cấu trúc:**
```csv
customer_id,cluster_id
customer_001,1
customer_002,2
customer_003,1
```

**Cột:**
- `customer_id` (string): Mã khách hàng
- `cluster_id` (int): ID cụm phân loại (kết quả từ K-means clustering)

## Output Files

### search_results_{keyword}.csv
```csv
ProductId,ProductCategoryName,MatchReason
prod_001,kem_duong_da,category
prod_002,serum,product_name
```

### top_products.csv
```csv
ProductId,ProductName,Category,TotalSales
prod_001,Kem dưỡng ẩm La Roche-Posay,kem_duong_da,125000000
prod_002,Serum Vitamin C The Ordinary,serum,105000000
```

### recommendations/personalized_{customerId}.csv
```csv
ProductId,ProductName,Category,Score,Reason
prod_001,Kem dưỡng ẩm La Roche-Posay,kem_duong_da,250000000,category_match_and_top_sales
prod_002,Serum Vitamin C The Ordinary,serum,105000000,top_sales_in_cluster
```

### orders_by_state.csv
```csv
State,TotalOrders
SP,42506
RJ,12852
MG,11635
```

### recommendations/personalized_{customerId}.csv
```csv
ProductId,ProductName,Category,Score,Reason
prod_001,Điện thoại iPhone 15,electronics,250000000,category_match_and_top_sales
prod_002,Laptop Dell XPS,computers,105000000,top_sales_in_cluster
```

## Lưu ý

1. Tất cả file CSV phải có header ở dòng đầu tiên
2. Các giá trị có thể chứa dấu phẩy phải được đặt trong dấu ngoặc kép
3. Encoding: UTF-8
4. Dòng trống sẽ bị bỏ qua
5. Nếu thiếu dữ liệu, hệ thống sẽ bỏ qua dòng đó

