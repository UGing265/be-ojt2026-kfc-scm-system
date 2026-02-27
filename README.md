# KFC Franchise Supply Chain - Backend

Backend microservices cho hệ thống quản lý chuỗi cung ứng nhượng quyền KFC (OJT 2026), xây dựng bằng .NET 8.

## 1) Kiến trúc tổng quan

Project được tách theo hướng microservices, gồm:

- `GatewayAPI`: API Gateway
- `Services/Authentication`: xác thực người dùng
- `Services/System`: quản trị hệ thống
- `Services/Retail`: nghiệp vụ bán lẻ
- `Services/Order`: nghiệp vụ đơn hàng
- `Services/Inventory`: nghiệp vụ tồn kho
- `Services/Finance`: nghiệp vụ tài chính
- `Services/Report`: báo cáo
- `Services/Feedback`: phản hồi
- `BuildingBlocks`: thư viện dùng chung (CORS, Swagger, JWT, HealthCheck, ...)
- `Databases`: scripts schema + sample data

## 2) Yêu cầu môi trường

- .NET SDK 8.x
- SQL Server
- (Tuỳ chọn) Docker Desktop nếu muốn chạy bằng container

Kiểm tra nhanh:

```bash
dotnet --version
```

## 3) Cấu trúc solution

- Solution: `KFCFranchiseSupplyChain.sln`
- Mỗi service có cấu trúc theo lớp:
  - `*.Domain`
  - `*.Application`
  - `*.Infrastructure`
  - `*.Presentation`

## 4) Chạy project

### Cách A - Chạy từng service (không Docker)

Ví dụ chạy Gateway:

```bash
dotnet run --project .\GatewayAPI\GatewayAPI.csproj
```

Ví dụ chạy một service nghiệp vụ:

```bash
dotnet run --project .\Services\Authentication\Authentication.Presentation\Authentication.Presentation.csproj
```

### Cách B - Chạy bằng Docker Compose

```bash
docker compose up --build
```

Chạy nền:

```bash
docker compose up -d --build
```

Dừng:

```bash
docker compose down
```

## 5) Build và kiểm tra lỗi

Build toàn bộ solution:

```bash
dotnet restore
dotnet build .\KFCFranchiseSupplyChain.sln
```

## 6) Swagger & JWT

Project đã có cấu hình Swagger + JWT Bearer trong `BuildingBlocks`:

- Swagger UI: `/swagger`
- Health check: `/health`

Lưu ý:
- Nếu Swagger hiển thị `No operations defined in spec!` thì service đó chưa có controller/action.
- Để test endpoint `[Authorize]`, cần cấu hình JWT hợp lệ trong `appsettings` hoặc biến môi trường:
  - `Jwt:Authority`
  - `Jwt:Audience`
  - `Jwt:RequireHttpsMetadata`

## 7) Database scripts

Thư mục `Databases` bao gồm:

- `Databases/Database`: script tạo schema theo từng domain
- `Databases/Samples`: script dữ liệu mẫu

## 8) Quy trình Git cơ bản

Tạo nhánh mới và push:

```bash
git checkout -b feature/ten-nhanh
git add .
git commit -m "Mô tả thay đổi"
git push -u origin feature/ten-nhanh
```
