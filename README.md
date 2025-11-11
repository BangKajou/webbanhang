# Web Bán Mỹ Phẩm - Đồ Án Dữ Liệu Lớn

Ứng dụng web bán mỹ phẩm trực tuyến sử dụng ASP.NET Core và MongoDB cho đồ án dữ liệu lớn. Hệ thống hỗ trợ quản lý sản phẩm mỹ phẩm, tìm kiếm thông minh, gợi ý sản phẩm cá nhân hóa và thống kê bán hàng.

## Cấu hình

### MongoDB Connection
Connection string đã được cấu hình trong `appsettings.json`:
```
mongodb://admin:admin@160.250.247.135:27017/webbanhang?authSource=webbanhang
```

## Cấu trúc dự án

- **Models/**: Các model dữ liệu (Product, Category, Order, User, CSVModels)
- **Controllers/**: API Controllers
  - **Basic CRUD**: ProductsController, CategoriesController, OrdersController
  - **MapReduce APIs**: SearchController, TopProductsController, RecommendationController, StatisticsController
- **Services/**: 
  - MongoDBService: Kết nối và thao tác với MongoDB
  - CSVService: Đọc/ghi CSV files (mô phỏng DFS)
- **MapReduce/**: Hệ thống MapReduce
  - **JobTracker**: Quản lý và phân phối jobs
  - **TaskTracker**: Xử lý Map và Reduce tasks
  - **Jobs/**: Các MapReduce jobs (SearchProductJob, TopProductsJob, RecommendationJob, OrdersByStateJob)

## API Endpoints

### Products (Sản phẩm)

- `GET /api/products` - Lấy danh sách tất cả sản phẩm
  - Query params: `categoryId` (optional) - Lọc theo danh mục
- `GET /api/products/{id}` - Lấy thông tin sản phẩm theo ID
- `POST /api/products` - Tạo sản phẩm mới
- `PUT /api/products/{id}` - Cập nhật sản phẩm
- `DELETE /api/products/{id}` - Xóa sản phẩm

### Categories (Danh mục)

- `GET /api/categories` - Lấy danh sách tất cả danh mục
- `GET /api/categories/{id}` - Lấy thông tin danh mục theo ID
- `POST /api/categories` - Tạo danh mục mới
- `PUT /api/categories/{id}` - Cập nhật danh mục
- `DELETE /api/categories/{id}` - Xóa danh mục

### Orders (Đơn hàng)

- `GET /api/orders` - Lấy danh sách đơn hàng
  - Query params: `userId` (optional) - Lọc theo người dùng
- `GET /api/orders/{id}` - Lấy thông tin đơn hàng theo ID
- `POST /api/orders` - Tạo đơn hàng mới
- `PUT /api/orders/{id}/status` - Cập nhật trạng thái đơn hàng
- `DELETE /api/orders/{id}` - Xóa đơn hàng

## MapReduce APIs (Đồ Án Dữ Liệu Lớn)

### 1. Tìm kiếm sản phẩm mỹ phẩm

- `GET /api/search?keyword=kem dưỡng` - Tìm kiếm sản phẩm mỹ phẩm theo từ khóa
  - Tìm trong tên sản phẩm, thương hiệu và danh mục (case-insensitive)
  - Ví dụ: tìm "serum", "kem dưỡng", "son môi", "La Roche-Posay"
  - Trả về top 20 sản phẩm khớp, sắp xếp theo độ phổ biến
  - Output: `Data/Output/search_results_{keyword}.csv`

### 2. Xếp hạng sản phẩm mỹ phẩm bán chạy

- `GET /api/topproducts?top=10` - Lấy top N sản phẩm mỹ phẩm bán chạy nhất
- `POST /api/topproducts/refresh` - Refresh dữ liệu top products
  - Tính tổng doanh thu theo product_id từ order_items.csv
  - Giúp xác định các sản phẩm mỹ phẩm hot nhất
  - Output: `Data/Output/top_products.csv`

### 3. Gợi ý sản phẩm mỹ phẩm cá nhân hóa

- `GET /api/recommendation/{customerId}` - Lấy 5 sản phẩm mỹ phẩm gợi ý cho khách hàng
  - Dựa trên cluster_id và lịch sử mua hàng mỹ phẩm
  - Ưu tiên sản phẩm thuộc category đã mua (ví dụ: khách hay mua serum → gợi ý serum khác)
  - Phân tích xu hướng mua hàng để đưa ra gợi ý phù hợp
  - Output: `Data/Output/recommendations/personalized_{customerId}.csv`
- `POST /api/recommendation/{customerId}/refresh` - Refresh gợi ý

### 4. Thống kê đơn hàng theo tỉnh/thành phố

- `GET /api/statistics/orders-by-state` - Lấy thống kê số lượng đơn hàng theo tỉnh/thành phố
  - Sắp xếp giảm dần theo số lượng đơn hàng
  - Output: `Data/Output/orders_by_state.csv`
- `POST /api/statistics/orders-by-state/refresh` - Refresh thống kê

## Chuẩn bị dữ liệu

Đặt các file CSV vào thư mục `Data/`:

- `products.csv` - Dữ liệu sản phẩm (product_id, product_name, category)
- `order_items.csv` - Chi tiết đơn hàng (order_id, product_id, price)
- `orders.csv` - Đơn hàng (order_id, customer_id)
- `customers.csv` - Khách hàng (customer_id, customer_state)
- `clusters.csv` - Phân cụm khách hàng (customer_id, cluster_id)

Format CSV: Header ở dòng đầu, các cột phân cách bằng dấu phẩy.

## Chạy ứng dụng

1. Restore packages:
```bash
dotnet restore
```

2. Chạy ứng dụng:
```bash
dotnet run
```

3. Truy cập Swagger UI:
```
https://localhost:5001/swagger
```

## Kiến trúc MapReduce

Hệ thống sử dụng mô hình MapReduce để xử lý dữ liệu lớn:

1. **Job Tracker**: Nhận yêu cầu từ Client, phân chia dữ liệu thành các splits, phân phối cho Task Trackers
2. **Task Tracker**: Thực hiện Map và Reduce phases
3. **Map Phase**: Đọc splits, ánh xạ dữ liệu thành key-value pairs, lưu vào Regions (M1, M2, M3, M4, M5)
4. **Reduce Phase**: Gom dữ liệu từ các regions, xử lý và tạo kết quả cuối cùng
5. **Output**: Lưu kết quả vào CSV files trong `Data/Output/` (mô phỏng DFS)

## Ví dụ sử dụng API

### Tạo danh mục
```json
POST /api/categories
{
  "name": "Kem dưỡng da",
  "description": "Các sản phẩm kem dưỡng da mặt và body"
}
```

### Tạo sản phẩm mỹ phẩm
```json
POST /api/products
{
  "name": "Kem dưỡng ẩm La Roche-Posay Toleriane Ultra",
  "description": "Kem dưỡng ẩm dành cho da nhạy cảm, không chứa paraben",
  "price": 450000,
  "categoryId": "category_id_here",
  "stock": 100,
  "imageUrl": "https://example.com/kem-duong-am.jpg",
  "brand": "La Roche-Posay",
  "volume": "40ml",
  "skinType": ["da nhạy cảm", "da khô"],
  "origin": "Pháp",
  "ingredients": ["Niacinamide", "Ceramide", "Glycerin"],
  "expiryDate": "2026-12-31T00:00:00Z"
}
```

### Tạo đơn hàng
```json
POST /api/orders
{
  "userId": "user_id_here",
  "items": [
    {
      "productId": "product_id_here",
      "quantity": 2,
      "price": 25000000
    }
  ],
  "shippingAddress": "123 Đường ABC, Quận XYZ, TP.HCM"
}
```

## Models

### Product (Sản phẩm mỹ phẩm)
- `Id`: ObjectId
- `Name`: Tên sản phẩm
- `Description`: Mô tả chi tiết
- `Price`: Giá bán
- `CategoryId`: ID danh mục
- `Stock`: Số lượng tồn kho
- `ImageUrl`: URL hình ảnh
- `Brand`: Thương hiệu (ví dụ: "La Roche-Posay", "The Ordinary")
- `Volume`: Dung tích (ví dụ: "30ml", "50g")
- `SkinType`: Danh sách loại da phù hợp (ví dụ: ["da dầu", "da khô"])
- `ExpiryDate`: Hạn sử dụng
- `Origin`: Xuất xứ (ví dụ: "Pháp", "Hàn Quốc")
- `Ingredients`: Danh sách thành phần chính
- `Rating`: Đánh giá trung bình (0-5)
- `ReviewCount`: Số lượng đánh giá
- `CreatedAt`, `UpdatedAt`: Thời gian tạo/cập nhật

### Category
- `Id`: ObjectId
- `Name`: Tên danh mục
- `Description`: Mô tả
- `CreatedAt`: Thời gian tạo

### Order
- `Id`: ObjectId
- `UserId`: ID người dùng
- `Items`: Danh sách sản phẩm trong đơn
- `TotalAmount`: Tổng tiền
- `Status`: Trạng thái (Pending, Processing, Shipped, Delivered, Cancelled)
- `ShippingAddress`: Địa chỉ giao hàng
- `CreatedAt`, `UpdatedAt`: Thời gian tạo/cập nhật

### User
- `Id`: ObjectId
- `Username`: Tên đăng nhập
- `Email`: Email
- `PasswordHash`: Mật khẩu đã hash
- `FullName`: Họ tên
- `Phone`: Số điện thoại
- `Address`: Địa chỉ
- `Role`: Vai trò (Customer, Admin)
- `CreatedAt`: Thời gian tạo

