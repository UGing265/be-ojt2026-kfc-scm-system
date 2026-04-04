
-- D. Sample
USE [master]
    GO
ALTER DATABASE [OJTSP26_inventory] SET READ_WRITE 
    GO
USE [OJTSP26_inventory]
    GO
SET IDENTITY_INSERT [dbo].[categories] ON;
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (1, N'Thịt & Gia Cầm', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (2, N'Hải Sản', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (3, N'Rau Củ Quả', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (4, N'Gia Vị & Sốt', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (5, N'Đồ Uống', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (6, N'Bánh & Đồ Ngọt', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (7, N'Vật Tư Vệ Sinh', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (8, N'Đồ Dùng Một Lần', NULL, 1);
INSERT INTO [dbo].[categories]
    (id, name, parent_id, is_active)
VALUES
    (9, N'Công Cụ Dụng Cụ', NULL, 1);
SET IDENTITY_INSERT [dbo].[categories] OFF;

SET IDENTITY_INSERT [dbo].[uom] ON;
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (1, N'Kg', N'Weight', 1, 1);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (2, N'Gram', N'Weight', 0.001, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (3, N'Tạ', N'Weight', 100, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (4, N'Tấn', N'Weight', 1000, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (5, N'Lít', N'Volume', 1, 1);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (6, N'Mililít', N'Volume', 0.001, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (7, N'Can 5l', N'Volume', 5, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (8, N'Can 20l', N'Volume', 20, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (9, N'Tank 100l', N'Volume', 100, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (10, N'Cái', N'Count', 1, 1);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (11, N'Gói', N'Count', 1, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (12, N'Chai', N'Count', 1, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (13, N'Lốc (6 Cái)', N'Count', 6, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (14, N'Khay', N'Count', 12, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (15, N'Hộp (24 Cái)', N'Count', 24, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (16, N'Thùng (Bên Trong)', N'Count', 50, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (17, N'Thùng Lớn (Carton)', N'Count', 200, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (18, N'Bao Lớn', N'Count', 500, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (19, N'Tệp (100 Tờ)', N'Count', 100, 0);
INSERT INTO [dbo].[uom]
    (id, name, category, conversion_ratio, is_base_unit)
VALUES
    (20, N'Cuộn', N'Count', 1, 0);
SET IDENTITY_INSERT [dbo].[uom] OFF;

SET IDENTITY_INSERT [dbo].[warehouses] ON;
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (1, N'KFC_WH001', N'Kho Quản Lý Hàng Vật Tư Vĩnh Lộc', N'Khu Công Nghiệp Số 3 Lô B, TP. HCM', N'19002969', N'wh.quanlyhangvattuvinhloc@logistics.kfcvietnam.com.vn', N'Kho Chứa Thiết Bị Vật Tư', 6431, 1, N'Cơ Sở Chính Chịu Trách Nhiệm Trung Chuyển Phân Phối Nguyên Liệu Khô Và Gia Vị Với Tiêu Chuẩn Chống Ẩm ISO 22000. Ứng Dụng Công Nghệ PTL Tiên Tiến.', 3);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (2, N'KFC_WH002', N'Kho Lưu Trữ Gà Sạch Tây Bắc Củ Chi', N'Khu Công Nghiệp Số 10 Lô D, TP. HCM', N'19004355', N'wh.luutrugasachtaybaccuchi@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 3827, 1, N'Kho Lưu Trữ Các Vật Liệu Bao Bì, Ly Giấy, Ống Hút Và Thiết Bị Vệ Sinh. Tần Suất Xuất Nhập Mỗi Ngày Lên Tới 20 Tấn Hàng, Phân Phối Cho Chi Nhánh Nội Thành.', 3);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (3, N'KFC_WH003', N'Trạm Trung Chuyển Đông Lạnh Hiệp Phước', N'Khu Công Nghiệp Số 83 Lô A, TP. HCM', N'19005695', N'wh.trungchuyendonglanhhiepphuoc@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 5291, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 3);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (4, N'KFC_WH004', N'Kho Bao Bì Giấy Bình Trị Đông', N'Khu Công Nghiệp Số 3 Lô A, TP. HCM', N'19001882', N'wh.baobigiaybinhtridong@logistics.kfcvietnam.com.vn', N'Kho Lạnh Hậu Cần', 3243, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 3);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (5, N'KFC_WH005', N'Kho Chuyên Dụng Rau Củ Salad Bình Điền', N'Khu Công Nghiệp Số 55 Lô A, TP. HCM', N'19002743', N'wh.chuyendungraucusaladbinhdien@logistics.kfcvietnam.com.vn', N'Kho Đồ Khô & Bao Bì', 4388, 1, N'Cơ Sở Chính Chịu Trách Nhiệm Trung Chuyển Phân Phối Nguyên Liệu Khô Và Gia Vị Với Tiêu Chuẩn Chống Ẩm ISO 22000. Ứng Dụng Công Nghệ PTL Tiên Tiến.', 5);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (6, N'KFC_WH006', N'Trạm Trung Chuyển Bánh Burger Thủ Đức', N'Khu Công Nghiệp Số 81 Lô D, TP. HCM', N'19007161', N'wh.trungchuyenbanhburgerthuduc@logistics.kfcvietnam.com.vn', N'Kho Chứa Thiết Bị Vật Tư', 2028, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 5);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (7, N'KFC_WH007', N'Trung Tâm Nhập Khẩu Bến Nghé', N'Khu Công Nghiệp Số 72 Lô D, TP. HCM', N'19004479', N'wh.nhapkhaubennghe@logistics.kfcvietnam.com.vn', N'Kho Lạnh Hậu Cần', 6043, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 9);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (8, N'KFC_WH008', N'Trung Tâm Điều Phối Gà Củ Chi', N'Khu Công Nghiệp Số 10 Lô C, TP. HCM', N'19009106', N'wh.dieuphoigacuchi@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 2411, 1, N'Kho Lưu Trữ Các Vật Liệu Bao Bì, Ly Giấy, Ống Hút Và Thiết Bị Vệ Sinh. Tần Suất Xuất Nhập Mỗi Ngày Lên Tới 20 Tấn Hàng, Phân Phối Cho Chi Nhánh Nội Thành.', 9);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (9, N'KFC_WH009', N'Trạm Giao Nhận Cát Lái ICD', N'Khu Công Nghiệp Số 66 Lô C, TP. HCM', N'19002942', N'wh.giaonhancatlaiicd@logistics.kfcvietnam.com.vn', N'Kho Chứa Thiết Bị Vật Tư', 4141, 1, N'Kho Lưu Trữ Các Vật Liệu Bao Bì, Ly Giấy, Ống Hút Và Thiết Bị Vệ Sinh. Tần Suất Xuất Nhập Mỗi Ngày Lên Tới 20 Tấn Hàng, Phân Phối Cho Chi Nhánh Nội Thành.', 9);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (10, N'KFC_WH010', N'Trung Tâm Phân Phối Lương Thực Quận 9', N'Khu Công Nghiệp Số 45 Lô B, TP. HCM', N'19007522', N'wh.luongthucquan9@logistics.kfcvietnam.com.vn', N'Kho Chứa Thiết Bị Vật Tư', 4299, 1, N'Cơ Sở Chính Chịu Trách Nhiệm Trung Chuyển Phân Phối Nguyên Liệu Khô Và Gia Vị Với Tiêu Chuẩn Chống Ẩm ISO 22000. Ứng Dụng Công Nghệ PTL Tiên Tiến.', 10);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (11, N'KFC_WH011', N'Tổng Kho Hậu Cần Lê Minh Xuân', N'Khu Công Nghiệp Số 66 Lô A, TP. HCM', N'19002224', N'wh.haucanleminhxuan@logistics.kfcvietnam.com.vn', N'Kho Đồ Khô & Bao Bì', 7933, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 10);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (12, N'KFC_WH012', N'Tổng Kho Phân Phối Mỡ Chiên An Lạc', N'Khu Công Nghiệp Số 91 Lô C, TP. HCM', N'19001705', N'wh.mochienanlac@logistics.kfcvietnam.com.vn', N'Kho Chứa Thiết Bị Vật Tư', 6979, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 10);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (13, N'KFC_WH013', N'Trung Tâm Điều Phối Syrup Tân Thới Hiệp', N'Khu Công Nghiệp Số 49 Lô C, TP. HCM', N'19002231', N'wh.dieuphoisyruptanthoihiep@logistics.kfcvietnam.com.vn', N'Kho Đồ Khô & Bao Bì', 5072, 1, N'Đây Là Kho Dự Trữ Đầu Cuối Chuyên Làm Mát Các Loại Rau Củ, Khoai Tây Chiên Sợi, Cung Cấp Sản Phẩm Bán Thành Phẩm Ngay Trong Ngày Với Quy Trình FIFO Nghiêm Ngặt.', 10);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (14, N'KFC_WH014', N'Kho Xử Lý Nhiệt Độ Thường Linh Trung', N'Khu Công Nghiệp Số 98 Lô A, TP. HCM', N'19002427', N'wh.xulynhietdothuonglinhtrung@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 2382, 1, N'Đây Là Kho Dự Trữ Đầu Cuối Chuyên Làm Mát Các Loại Rau Củ, Khoai Tây Chiên Sợi, Cung Cấp Sản Phẩm Bán Thành Phẩm Ngay Trong Ngày Với Quy Trình FIFO Nghiêm Ngặt.', 12);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (15, N'KFC_WH015', N'Trạm Lưu Trữ Nguyên Phụ Liệu Long Hậu', N'Khu Công Nghiệp Số 7 Lô A, TP. HCM', N'19003266', N'wh.luutrunguyenphulieulonghau@logistics.kfcvietnam.com.vn', N'Kho Lạnh Hậu Cần', 7577, 1, N'Đây Là Kho Dự Trữ Đầu Cuối Chuyên Làm Mát Các Loại Rau Củ, Khoai Tây Chiên Sợi, Cung Cấp Sản Phẩm Bán Thành Phẩm Ngay Trong Ngày Với Quy Trình FIFO Nghiêm Ngặt.', 12);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (16, N'KFC_WH016', N'Kho Đặc Biệt Lạnh Tân Thuận', N'Khu Công Nghiệp Số 86 Lô D, TP. HCM', N'19006840', N'wh.dacbietlanhtanthuan@logistics.kfcvietnam.com.vn', N'Kho Lạnh Hậu Cần', 2025, 1, N'Cơ Sở Chính Chịu Trách Nhiệm Trung Chuyển Phân Phối Nguyên Liệu Khô Và Gia Vị Với Tiêu Chuẩn Chống Ẩm ISO 22000. Ứng Dụng Công Nghệ PTL Tiên Tiến.', 12);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (17, N'KFC_WH017', N'Trạm Phân Phối Trung Tâm Tân Tạo', N'Khu Công Nghiệp Số 6 Lô A, TP. HCM', N'19009880', N'wh.tantao@logistics.kfcvietnam.com.vn', N'Kho Lạnh Hậu Cần', 2535, 1, N'Đây Là Kho Dự Trữ Đầu Cuối Chuyên Làm Mát Các Loại Rau Củ, Khoai Tây Chiên Sợi, Cung Cấp Sản Phẩm Bán Thành Phẩm Ngay Trong Ngày Với Quy Trình FIFO Nghiêm Ngặt.', 12);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (18, N'KFC_WH018', N'Kho Hậu Cần Dài Hạn Phú Mỹ', N'Khu Công Nghiệp Số 10 Lô C, TP. HCM', N'19007314', N'wh.haucandaihanphumy@logistics.kfcvietnam.com.vn', N'Kho Đồ Khô & Bao Bì', 3560, 1, N'Cơ Sở Chính Chịu Trách Nhiệm Trung Chuyển Phân Phối Nguyên Liệu Khô Và Gia Vị Với Tiêu Chuẩn Chống Ẩm ISO 22000. Ứng Dụng Công Nghệ PTL Tiên Tiến.', 18);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (19, N'KFC_WH019', N'Kho Nguyên Liệu Khô Sóng Thần', N'Khu Công Nghiệp Số 29 Lô A, TP. HCM', N'19001258', N'wh.nguyenlieukhosongthan@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 3364, 1, N'Chuyên Phục Vụ Lưu Trữ Thịt Gia Cầm Nhập Từ Nhà Cung Cấp C.P, Duy Trì Quy Định Kiểm Dịch Khắt Khe. Nhiệt Độ Bảo Quản Thực Tế -18 Độ C, Xuất Tần Suất Cao Cho Khu Vực HCM.', 18);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (20, N'KFC_WH020', N'Kho Lạnh Phía Nam VSIP', N'Khu Công Nghiệp Số 60 Lô C, TP. HCM', N'19009270', N'wh.lanhphianamvsip@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 4665, 1, N'Nhiệm Vụ Chính: Tiếp Nhận Nguồn Nguyên Liệu Tẩm Ướp Từ Nước Ngoài Về ICD Cát Lái, Điều Kiện Bảo Quản Nhiệt Độ Thường Xuyên Tối Ưu Dưới 24 Độ C.', 18);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (21, N'KFC_WH021', N'Tổng Kho Logistics Bình Dương', N'Khu Công Nghiệp Số 39 Lô B, TP. HCM', N'19003641', N'wh.logisticsbinhduong@logistics.kfcvietnam.com.vn', N'Kho Đồ Khô & Bao Bì', 5337, 1, N'Nhiệm Vụ Chính: Tiếp Nhận Nguồn Nguyên Liệu Tẩm Ướp Từ Nước Ngoài Về ICD Cát Lái, Điều Kiện Bảo Quản Nhiệt Độ Thường Xuyên Tối Ưu Dưới 24 Độ C.', 24);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (22, N'KFC_WH022', N'Kho Chuyên Dụng Rau Củ Salad Bình Điền', N'Khu Công Nghiệp Số 16 Lô B, TP. HCM', N'19002134', N'wh.chuyendungraucusaladbinhdien@logistics.kfcvietnam.com.vn', N'Kho Đồ Khô & Bao Bì', 5819, 1, N'Tổng Kho Lưu Trữ Và Bảo Quản Dầu Cọ Chiên Và Nước Ngọt Đóng Can. Trang Bị Hệ Thống Xuất Hàng Tự Động Tốc Độ Cao Chuyên Hỗ Trợ Các Chiến Dịch Mega Sale.', 24);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (23, N'KFC_WH023', N'Kho Nguyên Liệu Khô Sóng Thần', N'Khu Công Nghiệp Số 23 Lô A, TP. HCM', N'19007568', N'wh.nguyenlieukhosongthan@logistics.kfcvietnam.com.vn', N'Kho Chứa Thiết Bị Vật Tư', 1738, 1, N'Tổng Kho Lưu Trữ Và Bảo Quản Dầu Cọ Chiên Và Nước Ngọt Đóng Can. Trang Bị Hệ Thống Xuất Hàng Tự Động Tốc Độ Cao Chuyên Hỗ Trợ Các Chiến Dịch Mega Sale.', 24);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (24, N'KFC_WH024', N'Trung Tâm Điều Phối Gà Củ Chi', N'Khu Công Nghiệp Số 13 Lô A, TP. HCM', N'19002269', N'wh.dieuphoigacuchi@logistics.kfcvietnam.com.vn', N'Kho Trung Chuyển Lạnh', 7773, 1, N'Kho Lưu Trữ Các Vật Liệu Bao Bì, Ly Giấy, Ống Hút Và Thiết Bị Vệ Sinh. Tần Suất Xuất Nhập Mỗi Ngày Lên Tới 20 Tấn Hàng, Phân Phối Cho Chi Nhánh Nội Thành.', 24);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (25, N'VWH_PURCHASE', N'Virtual Purchase Warehouse', NULL, NULL, NULL, N'Virtual', 0, 1, N'Kho Hệ Thống Cho Khâu Mua Hàng', -1);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (26, N'VWH_SALE', N'Virtual Sale Warehouse', NULL, NULL, NULL, N'Virtual', 0, 1, N'Kho Hệ Thống Cho Khâu Bán Hàng', -1);
INSERT INTO [dbo].[warehouses]
    (id, warehouse_code, name, address, phone, email, warehouse_type, area_sqm, is_active, notes, manager_id)
VALUES
    (27, N'VWH_SCRAP', N'Virtual Scrap Warehouse', NULL, NULL, NULL, N'Virtual', 0, 1, N'Kho Hệ Thống Phế Phẩm Hao Hụt', -1);
SET IDENTITY_INSERT [dbo].[warehouses] OFF;

SET IDENTITY_INSERT [dbo].[locations] ON;
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (1, N'Kho Quản Lý Hàng Vật Tư Vĩnh Lộc', 'View', NULL, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (2, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-22)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (3, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-09)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (4, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid C-33)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (5, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid B-05)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (6, N'Zone Chờ Kiểm Định QC (Grid E-30)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (7, N'Zone Chờ Kiểm Định QC (Grid F-40)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (8, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid F-67)', 'Internal', 1, 1, 1);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (9, N'Kho Lưu Trữ Gà Sạch Tây Bắc Củ Chi', 'View', NULL, 1, 2);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (10, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-53)', 'Internal', 9, 1, 2);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (11, N'Zone Phân Loại Đầu Cấp (Grid F-18)', 'Internal', 9, 1, 2);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (12, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-94)', 'Internal', 9, 1, 2);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (13, N'Zone Phân Loại Đầu Cấp (Grid A-10)', 'Internal', 9, 1, 2);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (14, N'Trạm Trung Chuyển Đông Lạnh Hiệp Phước', 'View', NULL, 1, 3);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (15, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid A-26)', 'Internal', 14, 1, 3);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (16, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid B-31)', 'Internal', 14, 1, 3);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (17, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid A-05)', 'Internal', 14, 1, 3);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (18, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid E-97)', 'Internal', 14, 1, 3);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (19, N'Kho Bao Bì Giấy Bình Trị Đông', 'View', NULL, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (20, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid B-09)', 'Internal', 19, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (21, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-82)', 'Internal', 19, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (22, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-69)', 'Internal', 19, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (23, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-76)', 'Internal', 19, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (24, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-66)', 'Internal', 19, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (25, N'Zone Phân Loại Đầu Cấp (Grid A-41)', 'Internal', 19, 1, 4);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (26, N'Kho Chuyên Dụng Rau Củ Salad Bình Điền', 'View', NULL, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (27, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid A-10)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (28, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid F-98)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (29, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid D-45)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (30, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid A-62)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (31, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid A-21)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (32, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid F-77)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (33, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid B-16)', 'Internal', 26, 1, 5);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (34, N'Trạm Trung Chuyển Bánh Burger Thủ Đức', 'View', NULL, 1, 6);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (35, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid A-87)', 'Internal', 34, 1, 6);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (36, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid A-12)', 'Internal', 34, 1, 6);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (37, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid C-30)', 'Internal', 34, 1, 6);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (38, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid D-75)', 'Internal', 34, 1, 6);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (39, N'Trung Tâm Nhập Khẩu Bến Nghé', 'View', NULL, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (40, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid B-81)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (41, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-12)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (42, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-13)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (43, N'Zone Phân Loại Đầu Cấp (Grid F-35)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (44, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid F-04)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (45, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid F-46)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (46, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid A-95)', 'Internal', 39, 1, 7);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (47, N'Trung Tâm Điều Phối Gà Củ Chi', 'View', NULL, 1, 8);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (48, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid B-20)', 'Internal', 47, 1, 8);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (49, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid B-98)', 'Internal', 47, 1, 8);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (50, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid E-92)', 'Internal', 47, 1, 8);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (51, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-57)', 'Internal', 47, 1, 8);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (52, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid D-99)', 'Internal', 47, 1, 8);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (53, N'Trạm Giao Nhận Cát Lái ICD', 'View', NULL, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (54, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid B-40)', 'Internal', 53, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (55, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid C-45)', 'Internal', 53, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (56, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-27)', 'Internal', 53, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (57, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-07)', 'Internal', 53, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (58, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid E-92)', 'Internal', 53, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (59, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid B-82)', 'Internal', 53, 1, 9);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (60, N'Trung Tâm Phân Phối Lương Thực Quận 9', 'View', NULL, 1, 10);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (61, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-95)', 'Internal', 60, 1, 10);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (62, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid E-45)', 'Internal', 60, 1, 10);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (63, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-74)', 'Internal', 60, 1, 10);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (64, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-93)', 'Internal', 60, 1, 10);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (65, N'Tổng Kho Hậu Cần Lê Minh Xuân', 'View', NULL, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (66, N'Zone Phân Loại Đầu Cấp (Grid C-16)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (67, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid D-26)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (68, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid C-93)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (69, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid B-77)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (70, N'Zone Phân Loại Đầu Cấp (Grid E-61)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (71, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid D-44)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (72, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid E-29)', 'Internal', 65, 1, 11);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (73, N'Tổng Kho Phân Phối Mỡ Chiên An Lạc', 'View', NULL, 1, 12);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (74, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid D-77)', 'Internal', 73, 1, 12);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (75, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid B-80)', 'Internal', 73, 1, 12);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (76, N'Zone Chờ Kiểm Định QC (Grid A-42)', 'Internal', 73, 1, 12);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (77, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid A-41)', 'Internal', 73, 1, 12);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (78, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid A-37)', 'Internal', 73, 1, 12);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (79, N'Trung Tâm Điều Phối Syrup Tân Thới Hiệp', 'View', NULL, 1, 13);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (80, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid D-39)', 'Internal', 79, 1, 13);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (81, N'Zone Phân Loại Đầu Cấp (Grid B-13)', 'Internal', 79, 1, 13);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (82, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid A-22)', 'Internal', 79, 1, 13);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (83, N'Zone Phân Loại Đầu Cấp (Grid A-81)', 'Internal', 79, 1, 13);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (84, N'Zone Chờ Kiểm Định QC (Grid E-40)', 'Internal', 79, 1, 13);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (85, N'Kho Xử Lý Nhiệt Độ Thường Linh Trung', 'View', NULL, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (86, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid D-82)', 'Internal', 85, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (87, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid C-05)', 'Internal', 85, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (88, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid A-32)', 'Internal', 85, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (89, N'Zone Phân Loại Đầu Cấp (Grid D-98)', 'Internal', 85, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (90, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid F-88)', 'Internal', 85, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (91, N'Zone Phân Loại Đầu Cấp (Grid F-39)', 'Internal', 85, 1, 14);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (92, N'Trạm Lưu Trữ Nguyên Phụ Liệu Long Hậu', 'View', NULL, 1, 15);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (93, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid A-05)', 'Internal', 92, 1, 15);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (94, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid F-25)', 'Internal', 92, 1, 15);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (95, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-51)', 'Internal', 92, 1, 15);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (96, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-63)', 'Internal', 92, 1, 15);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (97, N'Kho Đặc Biệt Lạnh Tân Thuận', 'View', NULL, 1, 16);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (98, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-57)', 'Internal', 97, 1, 16);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (99, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-92)', 'Internal', 97, 1, 16);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (100, N'Zone Phân Loại Đầu Cấp (Grid E-52)', 'Internal', 97, 1, 16);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (101, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid A-25)', 'Internal', 97, 1, 16);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (102, N'Trạm Phân Phối Trung Tâm Tân Tạo', 'View', NULL, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (103, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-05)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (104, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid A-73)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (105, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid B-34)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (106, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid E-66)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (107, N'Zone Chờ Kiểm Định QC (Grid D-16)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (108, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid E-45)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (109, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-37)', 'Internal', 102, 1, 17);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (110, N'Kho Hậu Cần Dài Hạn Phú Mỹ', 'View', NULL, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (111, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-17)', 'Internal', 110, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (112, N'Zone Phân Loại Đầu Cấp (Grid C-74)', 'Internal', 110, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (113, N'Zone Phân Loại Đầu Cấp (Grid E-07)', 'Internal', 110, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (114, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-44)', 'Internal', 110, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (115, N'Zone Phân Loại Đầu Cấp (Grid B-74)', 'Internal', 110, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (116, N'Zone Phân Loại Đầu Cấp (Grid A-22)', 'Internal', 110, 1, 18);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (117, N'Kho Nguyên Liệu Khô Sóng Thần', 'View', NULL, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (118, N'Zone Chờ Kiểm Định QC (Grid D-61)', 'Internal', 117, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (119, N'Zone Phân Loại Đầu Cấp (Grid B-22)', 'Internal', 117, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (120, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid B-47)', 'Internal', 117, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (121, N'Zone Phân Loại Đầu Cấp (Grid C-13)', 'Internal', 117, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (122, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid E-82)', 'Internal', 117, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (123, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-93)', 'Internal', 117, 1, 19);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (124, N'Kho Lạnh Phía Nam VSIP', 'View', NULL, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (125, N'Zone Phân Loại Đầu Cấp (Grid C-41)', 'Internal', 124, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (126, N'Zone Phân Loại Đầu Cấp (Grid F-37)', 'Internal', 124, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (127, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid C-03)', 'Internal', 124, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (128, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid E-95)', 'Internal', 124, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (129, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid B-98)', 'Internal', 124, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (130, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid F-64)', 'Internal', 124, 1, 20);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (131, N'Tổng Kho Logistics Bình Dương', 'View', NULL, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (132, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid C-39)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (133, N'Zone Phân Loại Đầu Cấp (Grid E-50)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (134, N'Zone Phân Loại Đầu Cấp (Grid B-04)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (135, N'Zone Chờ Kiểm Định QC (Grid F-35)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (136, N'Zone Chờ Kiểm Định QC (Grid B-66)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (137, N'Zone Chờ Kiểm Định QC (Grid B-91)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (138, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid B-01)', 'Internal', 131, 1, 21);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (139, N'Kho Chuyên Dụng Rau Củ Salad Bình Điền', 'View', NULL, 1, 22);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (140, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-38)', 'Internal', 139, 1, 22);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (141, N'Zone Phân Loại Đầu Cấp (Grid D-04)', 'Internal', 139, 1, 22);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (142, N'Phân Khu Đóng Gói Phụ Đầu Ra (Grid D-94)', 'Internal', 139, 1, 22);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (143, N'Zone Phân Loại Đầu Cấp (Grid A-30)', 'Internal', 139, 1, 22);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (144, N'Kho Nguyên Liệu Khô Sóng Thần', 'View', NULL, 1, 23);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (145, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid A-71)', 'Internal', 144, 1, 23);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (146, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid E-25)', 'Internal', 144, 1, 23);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (147, N'Zone Phân Loại Đầu Cấp (Grid C-68)', 'Internal', 144, 1, 23);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (148, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid E-07)', 'Internal', 144, 1, 23);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (149, N'Trung Tâm Điều Phối Gà Củ Chi', 'View', NULL, 1, 24);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (150, N'Hành Lang Giao Nhận Chuyển Tiếp (Grid A-28)', 'Internal', 149, 1, 24);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (151, N'Zone Phân Loại Đầu Cấp (Grid D-32)', 'Internal', 149, 1, 24);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (152, N'Phân Khu Vật Liệu Nhựa Tiêu Hao (Grid D-60)', 'Internal', 149, 1, 24);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (153, N'Khoang Lưu Trữ Mật Độ Cao Tự Động (Grid D-66)', 'Internal', 149, 1, 24);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (154, N'Virtual - Vendors', N'Purchase', NULL, 1, 25);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (155, N'Virtual - Customers', N'Sale', NULL, 1, 26);
INSERT INTO [dbo].[locations]
    (id, name, type, parent_id, is_active, warehouse_id)
VALUES
    (156, N'Virtual - Inventory Loss', N'Scrap', NULL, 1, 27);
SET IDENTITY_INSERT [dbo].[locations] OFF;

SET IDENTITY_INSERT [dbo].[suppliers] ON;
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (1, N'Công Ty Cổ Phần Chăn Nuôi C.P Việt Nam', N'Phạm Hoàng Bách', N'0934429426', N'sales@channuoic.p.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (2, N'Tập Đoàn Dabaco', N'Phạm Hoàng Bách', N'0922693103', N'sales@dabaco.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (3, N'Chi Nhánh Vissan', N'Nguyễn Hữu Tài', N'0926800792', N'tai.nguyen@vissan.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (4, N'Công Ty Tnhh Thủy Sản Hùng Vương', N'Phạm Hoàng Bách', N'0932106566', N'sales@thuysanhungvuong.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (5, N'Công Ty Cổ Phần Nông Sản Vineco', N'Phạm Hoàng Bách', N'0979813312', N'sales@nongsanvineco.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (6, N'Công Ty Tnhh Daesang', N'Nguyễn Ngọc Huy', N'0908266827', N'huy.nguyen@daesang.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (7, N'Suntory Pepsico Việt Nam', N'Trần Minh Tuấn', N'0991985942', N'sales@suntorypepsico.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (8, N'Công Ty Tnhh Heinz Việt Nam', N'Trần Minh Tuấn', N'0917763011', N'sales@heinz.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (9, N'Công Ty Nước Chấm Nam Dương', N'Trần Minh Tuấn', N'0940604809', N'sales@nuocchamnamduong.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (10, N'Tập Đoàn Dầu Thực Vật Cái Lân', N'Trần Minh Tuấn', N'0968193731', N'tuan.tran@dauthucvatcailan.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (11, N'Nhựa Duy Tân', N'Lê Thanh Phương', N'0961518218', N'phuong.le@nhuaduytan.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (12, N'Tập Đoàn Mỹ Hảo', N'Trần Minh Tuấn', N'0935978874', N'tuan.tran@myhao.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (13, N'Bao Bì Giấy Sài Gòn', N'Vũ Minh Anh', N'0917724100', N'sales@baobigiaysaigon.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (14, N'Thiết Bị Vệ Sinh Karcher', N'Vũ Minh Anh', N'0900876672', N'anh.vu@thietbivesinhkarcher.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (15, N'Bánh Mì ABC Bakery', N'Phạm Hoàng Bách', N'0940545375', N'bach.pham@banhmiabcbakery.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (16, N'Nước Đá Tinh Khiết Hồng Phúc', N'Lê Quang Đạo', N'0914724231', N'dao.le@nuocdatinhkhiethongphuc.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (17, N'Nestlé Việt Nam', N'Lê Quang Đạo', N'0901642125', N'sales@nestle.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (18, N'Unilever Việt Nam', N'Phạm Hoàng Bách', N'0937298765', N'sales@unilever.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (19, N'Gà Giống Châu Á', N'Nguyễn Hữu Tài', N'0950799447', N'sales@gagiongchaua.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (20, N'Sữa Vinamilk', N'Bùi Thị Lan', N'0924962361', N'sales@suavinamilk.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (21, N'Tân Hiệp Phát', N'Bùi Thị Lan', N'0904120110', N'sales@tanhiepphat.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (22, N'Kinh Đô Mondelez', N'Vũ Minh Anh', N'0900133796', N'sales@kinhdomondelez.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (23, N'Thực Phẩm Cholimex', N'Bùi Thị Lan', N'0949179800', N'lan.bui@thucphamcholimex.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (24, N'Nam Vang Seafoods', N'Lê Thanh Phương', N'0955977512', N'sales@namvangseafoods.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (25, N'Ajinomoto Việt Nam', N'Nguyễn Ngọc Huy', N'0914683491', N'sales@ajinomoto.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (26, N'Sản Xuất Tiêu Đen Đắk Lắk', N'Bùi Thị Lan', N'0914720996', N'lan.bui@sanxuattieudendaklak.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (27, N'Gia Vị Vianco', N'Trần Minh Tuấn', N'0962159788', N'sales@giavivianco.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (28, N'Túi Giấy Tinh Hoa Á Châu', N'Trần Minh Tuấn', N'0952526065', N'sales@tuigiaytinhhoaachau.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (29, N'Inox 304 Hoàng Vũ', N'Bùi Thị Lan', N'0950009232', N'sales@inox304hoangvu.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
INSERT INTO [dbo].[suppliers]
    (id, name, contact_person, phone, email, address, is_active)
VALUES
    (30, N'Nhà Phân Phối Khoai Tây Lutosa', N'Bùi Thị Lan', N'0984509695', N'lan.bui@nhaphanphoikhoaitaylutosa.com.vn', N'Khu Công Nghiệp Chuyên Dụng Logistics', 1);
SET IDENTITY_INSERT [dbo].[suppliers] OFF;

SET IDENTITY_INSERT [dbo].[customers] ON;
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (1, N'KFC Trần Hưng Đạo', N'0918470838', N'tranhungdao.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (2, N'KFC Vincom Centre', N'0975518645', N'vincomcentre.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (3, N'KFC Bitexco', N'0901061593', N'bitexco.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (4, N'KFC Nguyễn Thái Học', N'0993861093', N'nguyenthaihoc.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (5, N'KFC Bùi Thị Xuân', N'0969208887', N'buithixuan.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (6, N'KFC Lê Lai', N'0935254050', N'lelai.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (7, N'KFC Phạm Ngũ Lão', N'0985594072', N'phamngulao.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (8, N'KFC Nguyễn Huệ', N'0947799193', N'nguyenhue.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (9, N'KFC Lê Lợi', N'0994203618', N'leloi.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (10, N'KFC Pasteur', N'0915634139', N'pasteur.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (11, N'KFC Hai Bà Trưng', N'0995544423', N'haibatrung.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (12, N'KFC Đinh Tiên Hoàng', N'0990067973', N'dinhtienhoang.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (13, N'KFC Lotte Mart Nam Sài Gòn', N'0916822662', N'lottemartnamsaigon.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (14, N'KFC Crescent Mall', N'0929397398', N'crescentmall.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (15, N'KFC Sc Vivocity', N'0924036662', N'scvivocity.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (16, N'KFC Huỳnh Tấn Phát', N'0906756763', N'huynhtanphat.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (17, N'KFC Nguyễn Thị Thập', N'0928290693', N'nguyenthithap.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (18, N'KFC Trần Xuân Soạn', N'0956789490', N'tranxuansoan.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (19, N'KFC Coopmart Lý Thường Kiệt', N'0936017066', N'coopmartlythuongkiet.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (20, N'KFC Vạn Hạnh Mall', N'0962468675', N'vanhanhmall.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (21, N'KFC Sư Vạn Hạnh', N'0968279545', N'suvanhanh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (22, N'KFC Ba Tháng Hai', N'0919299960', N'bathanghai.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (23, N'KFC Nguyễn Tri Phương', N'0901584918', N'nguyentriphuong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (24, N'KFC Hùng Vương Plaza', N'0917034424', N'hungvuongplaza.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (25, N'KFC An Dương Vương', N'0920887149', N'anduongvuong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (26, N'KFC Chợ Lớn', N'0921933831', N'cholon.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (27, N'KFC Hậu Giang', N'0929697910', N'haugiang.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (28, N'KFC Lũy Bán Bích', N'0904022949', N'luybanbich.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (29, N'KFC Âu Cơ', N'0993814949', N'auco.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (30, N'KFC Tân Kỳ Tân Quý', N'0998938607', N'tankytanquy.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (31, N'KFC Aeon Mall Tân Phú', N'0968364329', N'aeonmalltanphu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (32, N'KFC Big C Phú Thạnh', N'0924014728', N'bigcphuthanh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (33, N'KFC Hòa Bình', N'0971828712', N'hoabinh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (34, N'KFC Lãnh Binh Thăng', N'0966000749', N'lanhbinhthang.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (35, N'KFC Nguyễn Chí Thanh', N'0962899336', N'nguyenchithanh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (36, N'KFC Nguyễn Văn Cừ', N'0920161488', N'nguyenvancu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (37, N'KFC Cộng Hòa', N'0960419738', N'conghoa.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (38, N'KFC Maximark Cộng Hòa', N'0960716547', N'maximarkconghoa.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (39, N'KFC Hoàng Văn Thụ', N'0945835953', N'hoangvanthu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (40, N'KFC Lăng Cha Cả', N'0903206037', N'langchaca.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (41, N'KFC Trường Chinh', N'0976167187', N'truongchinh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (42, N'KFC Pico Plaza', N'0931387908', N'picoplaza.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (43, N'KFC Quang Trung', N'0971577812', N'quangtrung.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (44, N'KFC Ngã Sáu Gò Vấp', N'0956595962', N'ngasaugovap.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (45, N'KFC Nguyễn Thái Sơn', N'0938912132', N'nguyenthaison.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (46, N'KFC Phan Văn Trị', N'0972607592', N'phanvantri.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (47, N'KFC Emart Gò Vấp', N'0939427658', N'emartgovap.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (48, N'KFC Lê Đức Thọ', N'0983062220', N'leductho.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (49, N'KFC Thống Nhất', N'0964209807', N'thongnhat.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (50, N'KFC Phạm Văn Đồng', N'0950533246', N'phamvandong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (51, N'KFC Gigamall', N'0923284555', N'gigamall.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (52, N'KFC Kha Vạn Cân', N'0969077277', N'khavancan.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (53, N'KFC Võ Văn Ngân', N'0909667033', N'vovanngan.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (54, N'KFC Vincom Thủ Đức', N'0913564557', N'vincomthuduc.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (55, N'KFC Coopmart Xa Lộ Hà Nội', N'0943670372', N'coopmartxalohanoi.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (56, N'KFC Đỗ Xuân Hợp', N'0958674274', N'doxuanhop.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (57, N'KFC Lê Văn Việt', N'0922225365', N'levanviet.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (58, N'KFC Nguyễn Duy Trinh', N'0990837505', N'nguyenduytrinh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (59, N'KFC Trần Não', N'0967153018', N'trannao.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (60, N'KFC Thảo Điền Pearl', N'0975396031', N'thaodienpearl.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (61, N'KFC Masteri Thảo Điền', N'0983565685', N'masterithaodien.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (62, N'KFC Cantavil', N'0924255635', N'cantavil.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (63, N'KFC Landmark 81', N'0926374085', N'landmark81.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (64, N'KFC Vinhomes Central Park', N'0925141909', N'vinhomescentralpark.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (65, N'KFC Pearl Plaza', N'0955484778', N'pearlplaza.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (66, N'KFC Bạch Đằng', N'0984099186', N'bachdang.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (67, N'KFC Phan Đăng Lưu', N'0924821131', N'phandangluu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (68, N'KFC Nguyễn Văn Đậu', N'0928367598', N'nguyenvandau.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (69, N'KFC Phan Xích Long', N'0934747686', N'phanxichlong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (70, N'KFC Lê Quang Định', N'0913368680', N'lequangdinh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (71, N'KFC Nơ Trang Long', N'0921420732', N'notranglong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (72, N'KFC Xô Viết Nghệ Tĩnh', N'0937737124', N'xovietnghetinh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (73, N'KFC Bến Xe Miền Đông', N'0950419757', N'benxemiendong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (74, N'KFC Quốc Lộ 13', N'0930934818', N'quoclo13.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (75, N'KFC Hiệp Bình Chánh', N'0905045244', N'hiepbinhchanh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (76, N'KFC Nguyễn Ảnh Thủ', N'0942380728', N'nguyenanhthu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (77, N'KFC Lê Văn Khương', N'0947221590', N'levankhuong.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (78, N'KFC Phan Văn Hớn', N'0979042266', N'phanvanhon.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (79, N'KFC Bà Điểm', N'0974689722', N'badiem.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (80, N'KFC Tô Ký', N'0915119473', N'toky.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (81, N'KFC Nguyễn Trãi', N'0961194849', N'nguyentrai.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (82, N'KFC Phạm Hùng', N'0958660211', N'phamhung.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (83, N'KFC Nguyễn Oanh', N'0938005690', N'nguyenoanh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (84, N'KFC Cách Mạng Tháng Tám', N'0904336142', N'cachmangthangtam.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (85, N'KFC Điện Biên Phủ', N'0982059844', N'dienbienphu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (86, N'KFC Nguyễn Đình Chiểu', N'0993519296', N'nguyendinhchieu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (87, N'KFC Võ Văn Tần', N'0982583891', N'vovantan.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (88, N'KFC Nam Kỳ Khởi Nghĩa', N'0951011642', N'namkykhoinghia.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (89, N'KFC Hoàng Hoa Thám', N'0911167863', N'hoanghoatham.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (90, N'KFC Nguyễn Thượng Hiền', N'0946481214', N'nguyenthuonghien.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (91, N'KFC Ngô Gia Tự', N'0905061929', N'ngogiatu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (92, N'KFC Lý Thái Tổ', N'0987849409', N'lythaito.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (93, N'KFC Trần Phú', N'0937444498', N'tranphu.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (94, N'KFC An Bình', N'0974451574', N'anbinh.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (95, N'KFC Phạm Đình Hổ', N'0933967980', N'phamdinhho.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (96, N'KFC Minh Phụng', N'0929247124', N'minhphung.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (97, N'KFC Bình Qưới', N'0914121701', N'binhquoi.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (98, N'KFC Thanh Đa', N'0946401907', N'thanhda.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (99, N'KFC Phú Mỹ Hưng', N'0985160309', N'phumyhung.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
INSERT INTO [dbo].[customers]
    (id, customer_name, phone, email, address, is_active)
VALUES
    (100, N'KFC Ngã Tư Bảy Hiền', N'0996481804', N'ngatubayhien.store@kfcvietnam.com.vn', N'Chi Nhánh Cửa Hàng Tại TTTM Hiện Đại', 1);
SET IDENTITY_INSERT [dbo].[customers] OFF;

SET IDENTITY_INSERT [dbo].[products] ON;
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (1, N'Phi Lê Gà Tươi C.P (Cắt Sẵn)', N'KFC_PRD0001', N'Nguyên Liệu Thô', 1, 3, 1, 101250, 75000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (2, N'Cánh Gà Cấp Đông', N'KFC_PRD0002', N'Nguyên Liệu Thô', 1, 3, 1, 114750, 85000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (3, N'Đùi Gà Nguyên Xương', N'KFC_PRD0003', N'Nguyên Liệu Thô', 1, 3, 1, 97200, 72000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (4, N'Gà Viên Phô Mai (Dạng Popcorn)', N'KFC_PRD0004', N'Nguyên Liệu Thô', 1, 3, 1, 141750, 105000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (5, N'Thịt Gà Xay (Làm Nhân Tart)', N'KFC_PRD0005', N'Nguyên Liệu Thô', 1, 3, 1, 91800, 68000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (6, N'Phi Lê Ức Gà Không Da', N'KFC_PRD0006', N'Nguyên Liệu Thô', 1, 3, 1, 105300, 78000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (7, N'Đùi Gà Góc Tư Lớn Nguyên Da', N'KFC_PRD0007', N'Nguyên Liệu Thô', 1, 4, 1, 87750, 65000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (8, N'Thịt Viên Gà Truyền Thống', N'KFC_PRD0008', N'Nguyên Liệu Thô', 1, 3, 1, 121500, 90000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (9, N'Cốt Lết Gà Tẩm Bột', N'KFC_PRD0009', N'Nguyên Liệu Thô', 1, 3, 1, 141750, 105000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (10, N'Sụn Gà Cắt Nhỏ (Đóng Gói)', N'KFC_PRD0010', N'Nguyên Liệu Thô', 1, 3, 1, 162000, 120000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (11, N'Tôm Cấp Đông (Dạng Cuộn)', N'KFC_PRD0011', N'Nguyên Liệu Thô', 1, 3, 2, 283500, 210000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (12, N'Cá Phi Lê Tuyết Tẩm Bột Xù', N'KFC_PRD0012', N'Nguyên Liệu Thô', 1, 3, 2, 202500, 150000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (13, N'Mực Khoanh Cấp Đông', N'KFC_PRD0013', N'Nguyên Liệu Thô', 1, 3, 2, 236250, 175000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (14, N'Chả Cá Viên Hải Sản', N'KFC_PRD0014', N'Nguyên Liệu Thô', 1, 3, 2, 155250, 115000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (15, N'Tôm Tẩm Bột (Chiên)', N'KFC_PRD0015', N'Nguyên Liệu Thô', 1, 3, 2, 330750, 245000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (16, N'Thanh Cua Nhật Bản', N'KFC_PRD0016', N'Nguyên Liệu Thô', 1, 3, 2, 175500, 130000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (17, N'Hải Sản Tổng Hợp (Mix)', N'KFC_PRD0017', N'Nguyên Liệu Thô', 1, 3, 2, 202500, 150000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (18, N'Sứa Biển Ướp (Đóng Khay)', N'KFC_PRD0018', N'Nguyên Liệu Thô', 1, 3, 2, 135000, 100000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (19, N'Cá Hồi Cắt Vụn (Dạng Popcorn)', N'KFC_PRD0019', N'Nguyên Liệu Thô', 1, 3, 2, 310500, 230000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (20, N'Vây Mực Tẩm Bột', N'KFC_PRD0020', N'Nguyên Liệu Thô', 1, 3, 2, 263250, 195000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (21, N'Khoai Tây Cắt Sợi Cấp Đông', N'KFC_PRD0021', N'Nguyên Liệu Thô', 1, 3, 3, 43200, 32000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (22, N'Bắp Cải Cắt Sẵn (Trộn Salad)', N'KFC_PRD0022', N'Nguyên Liệu Thô', 1, 3, 3, 33750, 25000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (23, N'Cà Rốt Thái Sợi', N'KFC_PRD0023', N'Nguyên Liệu Thô', 1, 3, 3, 24300, 18000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (24, N'Hành Tây Thái Khoanh (Ngâm Giấm)', N'KFC_PRD0024', N'Nguyên Liệu Thô', 1, 3, 3, 29700, 22000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (25, N'Cà Chua Cắt Lát', N'KFC_PRD0025', N'Nguyên Liệu Thô', 1, 3, 3, 43200, 32000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (26, N'Xà Lách Iceberg Tươi', N'KFC_PRD0026', N'Nguyên Liệu Thô', 1, 3, 3, 64800, 48000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (27, N'Ngô Ngọt (Đóng Túi)', N'KFC_PRD0027', N'Nguyên Liệu Thô', 1, 3, 3, 51300, 38000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (28, N'Khoai Lang Cắt Miếng', N'KFC_PRD0028', N'Nguyên Liệu Thô', 1, 3, 3, 45900, 34000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (29, N'Khoai Tây Nghiền Dạng Bột', N'KFC_PRD0029', N'Nguyên Liệu Thô', 1, 3, 3, 91800, 68000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (30, N'Chanh Tươi Cắt Lát', N'KFC_PRD0030', N'Nguyên Liệu Thô', 1, 3, 3, 33750, 25000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (31, N'Bột Tẩm Gà Rán (Công Thức KFC)', N'KFC_PRD0031', N'Nguyên Liệu Thô', 1, 3, 4, 168750, 125000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (32, N'Bột Phủ Gà Giòn Cay (Hot & Spicy)', N'KFC_PRD0032', N'Nguyên Liệu Thô', 1, 3, 4, 182250, 135000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (33, N'Tương Ớt Gói 10g KFC', N'KFC_PRD0033', N'Nguyên Liệu Thô', 11, 17, 4, 101250, 75000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (34, N'Tương Cà Đậm Đặc', N'KFC_PRD0034', N'Nguyên Liệu Thô', 11, 17, 4, 128250, 95000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (35, N'Sốt Mayonnaise Nguyên Bản', N'KFC_PRD0035', N'Nguyên Liệu Thô', 5, 8, 4, 87750, 65000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (36, N'Dầu Cọ Chiên (Dùng Cho Bếp)', N'KFC_PRD0036', N'Nguyên Liệu Thô', 5, 8, 4, 702000, 520000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (37, N'Sốt Tiêu Đen', N'KFC_PRD0037', N'Nguyên Liệu Thô', 5, 8, 4, 148500, 110000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (38, N'Sốt Sữa Chua (Dùng Salad)', N'KFC_PRD0038', N'Nguyên Liệu Thô', 5, 7, 4, 94500, 70000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (39, N'Muối Nêm (Dùng Cho Khoai)', N'KFC_PRD0039', N'Nguyên Liệu Thô', 1, 3, 4, 132300, 98000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (40, N'Sốt Cà Chua (Dùng Cơm Gà)', N'KFC_PRD0040', N'Nguyên Liệu Thô', 5, 8, 4, 195750, 145000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (41, N'Syrup Nước Ngọt (Bag-in-Box)', N'KFC_PRD0041', N'Nguyên Liệu Thô', 5, 8, 5, 918000, 680000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (42, N'Syrup 7UP (Dùng Cho Máy)', N'KFC_PRD0042', N'Nguyên Liệu Thô', 5, 8, 5, 837000, 620000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (43, N'Syrup Cam (Dùng Cho Máy)', N'KFC_PRD0043', N'Nguyên Liệu Thô', 5, 8, 5, 837000, 620000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (44, N'Bột Trà Chanh Pha Sẵn', N'KFC_PRD0044', N'Nguyên Liệu Thô', 1, 3, 5, 486000, 360000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (45, N'Bột Cacao Sữa', N'KFC_PRD0045', N'Nguyên Liệu Thô', 1, 3, 5, 553500, 410000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (46, N'Syrup Trà Đào', N'KFC_PRD0046', N'Nguyên Liệu Thô', 5, 7, 5, 351000, 260000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (47, N'Nước Suối Đóng Chai 500ml', N'KFC_PRD0047', N'Nguyên Liệu Thô', 12, 17, 5, 101250, 75000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (48, N'Bột Sữa Pha Đồ Uống', N'KFC_PRD0048', N'Nguyên Liệu Thô', 1, 3, 5, 297000, 220000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (49, N'Đào Ngâm Đường', N'KFC_PRD0049', N'Nguyên Liệu Thô', 10, 17, 5, 263250, 195000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (50, N'Trân Châu Đen', N'KFC_PRD0050', N'Nguyên Liệu Thô', 1, 3, 5, 148500, 110000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (51, N'Đế Bánh Tart Trứng', N'KFC_PRD0051', N'Nguyên Liệu Thô', 10, 17, 6, 189000, 140000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (52, N'Hỗn Hợp Trứng Sữa (Làm Tart)', N'KFC_PRD0052', N'Nguyên Liệu Thô', 5, 7, 6, 155250, 115000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (53, N'Bánh Burger Mè (Cắt Đôi)', N'KFC_PRD0053', N'Nguyên Liệu Thô', 10, 16, 6, 29700, 22000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (54, N'Bánh Tortilla Cuộn', N'KFC_PRD0054', N'Nguyên Liệu Thô', 10, 16, 6, 56700, 42000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (55, N'Kem Tươi Mix (Dùng Sundae)', N'KFC_PRD0055', N'Nguyên Liệu Thô', 5, 8, 6, 378000, 280000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (56, N'Sốt Cam Ngọt (Tráng Miệng)', N'KFC_PRD0056', N'Nguyên Liệu Thô', 5, 7, 6, 101250, 75000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (57, N'Bánh Mì Burger', N'KFC_PRD0057', N'Nguyên Liệu Thô', 10, 16, 6, 43200, 32000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (58, N'Panna Cotta (Thạch Sữa)', N'KFC_PRD0058', N'Nguyên Liệu Thô', 10, 15, 6, 202500, 150000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (59, N'Bánh Oreo Vụn', N'KFC_PRD0059', N'Nguyên Liệu Thô', 1, 3, 6, 128250, 95000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (60, N'Sốt Thanh Long', N'KFC_PRD0060', N'Nguyên Liệu Thô', 5, 7, 6, 162000, 120000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (61, N'Dung Dịch Tẩy Dầu Chiên', N'KFC_PRD0061', N'Thiết Bị', 5, 8, 7, 209250, 155000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (62, N'Viên Tẩy Cặn Nồi Inox', N'KFC_PRD0062', N'Thiết Bị', 5, 8, 7, 303750, 225000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (63, N'Bình Xịt Khử Mùi', N'KFC_PRD0063', N'Thiết Bị', 5, 8, 7, 175500, 130000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (64, N'Nước Rửa Tay Công Nghiệp', N'KFC_PRD0064', N'Thiết Bị', 5, 7, 7, 236250, 175000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (65, N'Cọ Vệ Sinh Inox Dài', N'KFC_PRD0065', N'Thiết Bị', 10, 17, 7, 91800, 68000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (66, N'Nước Lau Sàn', N'KFC_PRD0066', N'Thiết Bị', 5, 8, 7, 155250, 115000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (67, N'Găng Tay Vệ Sinh Chịu Nhiệt', N'KFC_PRD0067', N'Thiết Bị', 10, 16, 7, 132300, 98000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (68, N'Túi Rác Đen Cỡ Lớn', N'KFC_PRD0068', N'Thiết Bị', 20, 17, 7, 101250, 75000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (69, N'Miếng Rửa Chén (Bọt Biển)', N'KFC_PRD0069', N'Thiết Bị', 10, 19, 7, 43200, 32000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (70, N'Nước Lau Kính', N'KFC_PRD0070', N'Thiết Bị', 12, 17, 7, 91800, 68000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (71, N'Cốc Nhựa Dùng Một Lần', N'KFC_PRD0071', N'Bao Bì', 10, 17, 8, 263250, 195000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (72, N'Ly Giấy Đựng Đồ Uống', N'KFC_PRD0072', N'Bao Bì', 10, 17, 8, 216000, 160000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (73, N'Nắp Ly Nhựa', N'KFC_PRD0073', N'Bao Bì', 10, 17, 8, 155250, 115000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (74, N'Hộp Đựng Thức Ăn Mang Đi', N'KFC_PRD0074', N'Bao Bì', 10, 17, 8, 337500, 250000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (75, N'Xô Gà 6 Miếng', N'KFC_PRD0075', N'Bao Bì', 10, 17, 8, 391500, 290000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (76, N'Túi Giấy Đựng Khoai', N'KFC_PRD0076', N'Bao Bì', 10, 19, 8, 189000, 140000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (77, N'Giấy Gói Burger Chống Thấm', N'KFC_PRD0077', N'Bao Bì', 10, 19, 8, 182250, 135000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (78, N'Găng Tay Nilon Dùng Một Lần', N'KFC_PRD0078', N'Bao Bì', 10, 19, 8, 64800, 48000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (79, N'Khăn Giấy Ăn', N'KFC_PRD0079', N'Bao Bì', 20, 17, 8, 162000, 120000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (80, N'Ống Hút Giấy', N'KFC_PRD0080', N'Bao Bì', 10, 19, 8, 148500, 110000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (81, N'Kẹp Gắp Thực Phẩm Inox', N'KFC_PRD0081', N'Thiết Bị', 10, 16, 9, 155250, 115000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (82, N'Xẻng Lật Burger', N'KFC_PRD0082', N'Thiết Bị', 10, 16, 9, 132300, 98000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (83, N'Rổ Nhúng Bột Chiên', N'KFC_PRD0083', N'Thiết Bị', 10, 16, 9, 276750, 205000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (84, N'Lưới Lọc Dầu Chiên', N'KFC_PRD0084', N'Thiết Bị', 10, 17, 9, 580500, 430000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (85, N'Nhiệt Kế Hồng Ngoại', N'KFC_PRD0085', N'Thiết Bị', 10, 16, 9, 729000, 540000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (86, N'Khay Kẹp Gà Giữ Nóng', N'KFC_PRD0086', N'Thiết Bị', 10, 16, 9, 402300, 298000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (87, N'Máy Hẹn Giờ Nhà Bếp', N'KFC_PRD0087', N'Thiết Bị', 10, 16, 9, 918000, 680000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (88, N'Chai Rót Sốt', N'KFC_PRD0088', N'Thiết Bị', 10, 16, 9, 191700, 142000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (89, N'Dao Cắt Thùng', N'KFC_PRD0089', N'Thiết Bị', 10, 16, 9, 78300, 58000, 1);
INSERT INTO [dbo].[products]
    (id, name, code, product_type, base_uom_id, purchase_uom_id, category_id, sale_price, stock_price, is_active)
VALUES
    (90, N'Khuôn Nhúng Trứng', N'KFC_PRD0090', N'Thiết Bị', 10, 16, 9, 128250, 95000, 1);
SET IDENTITY_INSERT [dbo].[products] OFF;

SET IDENTITY_INSERT [dbo].[product_lots] ON;
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (1, 1, N'LOT-KFC-202603-001-279', N'2026-10-20 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (2, 1, N'LOT-KFC-202603-001-667', N'2026-09-15 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (3, 1, N'LOT-KFC-202603-001-143', N'2026-04-15 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (4, 2, N'LOT-KFC-202603-002-852', N'2026-12-23 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (5, 2, N'LOT-KFC-202603-002-439', N'2026-12-24 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (6, 2, N'LOT-KFC-202603-002-460', N'2027-02-18 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (7, 3, N'LOT-KFC-202603-003-385', N'2026-06-03 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (8, 3, N'LOT-KFC-202603-003-623', N'2026-10-26 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (9, 3, N'LOT-KFC-202603-003-462', N'2027-01-16 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (10, 4, N'LOT-KFC-202603-004-807', N'2026-08-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (11, 5, N'LOT-KFC-202603-005-373', N'2026-11-19 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (12, 5, N'LOT-KFC-202603-005-951', N'2026-10-11 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (13, 5, N'LOT-KFC-202603-005-159', N'2026-06-18 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (14, 6, N'LOT-KFC-202603-006-386', N'2026-10-30 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (15, 6, N'LOT-KFC-202603-006-770', N'2027-03-17 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (16, 7, N'LOT-KFC-202603-007-695', N'2026-12-31 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (17, 7, N'LOT-KFC-202603-007-234', N'2026-10-19 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (18, 8, N'LOT-KFC-202603-008-681', N'2026-10-29 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (19, 9, N'LOT-KFC-202603-009-592', N'2026-12-16 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (20, 9, N'LOT-KFC-202603-009-597', N'2026-04-08 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (21, 10, N'LOT-KFC-202603-010-558', N'2026-12-02 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (22, 10, N'LOT-KFC-202603-010-175', N'2026-04-15 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (23, 10, N'LOT-KFC-202603-010-362', N'2027-02-17 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (24, 11, N'LOT-KFC-202603-011-206', N'2026-10-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (25, 12, N'LOT-KFC-202603-012-187', N'2027-01-29 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (26, 13, N'LOT-KFC-202603-013-292', N'2026-10-22 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (27, 14, N'LOT-KFC-202603-014-840', N'2027-01-19 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (28, 15, N'LOT-KFC-202603-015-925', N'2026-04-26 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (29, 15, N'LOT-KFC-202603-015-326', N'2026-11-20 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (30, 15, N'LOT-KFC-202603-015-466', N'2027-03-18 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (31, 16, N'LOT-KFC-202603-016-751', N'2026-11-10 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (32, 16, N'LOT-KFC-202603-016-340', N'2026-04-18 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (33, 17, N'LOT-KFC-202603-017-632', N'2026-05-21 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (34, 17, N'LOT-KFC-202603-017-749', N'2026-08-16 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (35, 17, N'LOT-KFC-202603-017-847', N'2026-07-12 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (36, 18, N'LOT-KFC-202603-018-301', N'2026-08-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (37, 19, N'LOT-KFC-202603-019-144', N'2027-03-20 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (38, 19, N'LOT-KFC-202603-019-624', N'2026-09-26 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (39, 20, N'LOT-KFC-202603-020-957', N'2026-11-17 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (40, 21, N'LOT-KFC-202603-021-990', N'2026-07-26 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (41, 21, N'LOT-KFC-202603-021-628', N'2026-07-28 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (42, 21, N'LOT-KFC-202603-021-694', N'2026-08-29 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (43, 22, N'LOT-KFC-202603-022-976', N'2026-08-02 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (44, 23, N'LOT-KFC-202603-023-225', N'2027-03-09 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (45, 23, N'LOT-KFC-202603-023-986', N'2026-04-22 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (46, 23, N'LOT-KFC-202603-023-344', N'2026-11-07 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (47, 24, N'LOT-KFC-202603-024-221', N'2026-08-28 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (48, 25, N'LOT-KFC-202603-025-223', N'2026-08-22 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (49, 26, N'LOT-KFC-202603-026-334', N'2027-02-21 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (50, 26, N'LOT-KFC-202603-026-786', N'2026-10-06 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (51, 27, N'LOT-KFC-202603-027-695', N'2026-04-12 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (52, 27, N'LOT-KFC-202603-027-166', N'2026-08-02 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (53, 28, N'LOT-KFC-202603-028-145', N'2026-11-05 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (54, 28, N'LOT-KFC-202603-028-673', N'2026-11-29 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (55, 28, N'LOT-KFC-202603-028-389', N'2026-06-02 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (56, 29, N'LOT-KFC-202603-029-428', N'2026-08-08 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (57, 30, N'LOT-KFC-202603-030-328', N'2027-03-25 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (58, 30, N'LOT-KFC-202603-030-529', N'2027-03-20 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (59, 31, N'LOT-KFC-202603-031-128', N'2026-05-15 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (60, 32, N'LOT-KFC-202603-032-698', N'2026-12-14 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (61, 32, N'LOT-KFC-202603-032-665', N'2026-05-24 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (62, 32, N'LOT-KFC-202603-032-890', N'2026-12-12 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (63, 33, N'LOT-KFC-202603-033-643', N'2026-09-25 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (64, 33, N'LOT-KFC-202603-033-679', N'2026-11-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (65, 33, N'LOT-KFC-202603-033-606', N'2026-12-19 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (66, 34, N'LOT-KFC-202603-034-144', N'2026-05-07 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (67, 34, N'LOT-KFC-202603-034-980', N'2026-10-17 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (68, 35, N'LOT-KFC-202603-035-186', N'2026-07-13 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (69, 35, N'LOT-KFC-202603-035-530', N'2026-10-23 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (70, 35, N'LOT-KFC-202603-035-181', N'2026-06-05 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (71, 36, N'LOT-KFC-202603-036-930', N'2026-07-19 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (72, 37, N'LOT-KFC-202603-037-996', N'2026-08-03 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (73, 38, N'LOT-KFC-202603-038-919', N'2026-10-08 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (74, 38, N'LOT-KFC-202603-038-659', N'2026-09-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (75, 39, N'LOT-KFC-202603-039-925', N'2027-02-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (76, 39, N'LOT-KFC-202603-039-889', N'2027-02-11 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (77, 39, N'LOT-KFC-202603-039-766', N'2026-06-15 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (78, 40, N'LOT-KFC-202603-040-549', N'2026-11-16 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (79, 41, N'LOT-KFC-202603-041-263', N'2026-08-14 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (80, 42, N'LOT-KFC-202603-042-722', N'2027-02-27 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (81, 42, N'LOT-KFC-202603-042-480', N'2026-05-25 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (82, 43, N'LOT-KFC-202603-043-479', N'2026-12-05 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (83, 44, N'LOT-KFC-202603-044-734', N'2026-11-29 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (84, 45, N'LOT-KFC-202603-045-501', N'2026-11-10 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (85, 45, N'LOT-KFC-202603-045-406', N'2026-06-18 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (86, 45, N'LOT-KFC-202603-045-180', N'2026-05-01 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (87, 46, N'LOT-KFC-202603-046-861', N'2026-07-30 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (88, 46, N'LOT-KFC-202603-046-231', N'2026-11-02 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (89, 46, N'LOT-KFC-202603-046-887', N'2027-01-23 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (90, 47, N'LOT-KFC-202603-047-213', N'2026-11-27 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (91, 47, N'LOT-KFC-202603-047-495', N'2027-03-11 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (92, 48, N'LOT-KFC-202603-048-166', N'2027-02-22 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (93, 49, N'LOT-KFC-202603-049-565', N'2026-05-01 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (94, 49, N'LOT-KFC-202603-049-709', N'2026-08-27 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (95, 49, N'LOT-KFC-202603-049-405', N'2026-12-11 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (96, 50, N'LOT-KFC-202603-050-658', N'2027-03-06 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (97, 50, N'LOT-KFC-202603-050-894', N'2026-07-12 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (98, 51, N'LOT-KFC-202603-051-104', N'2026-08-22 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (99, 51, N'LOT-KFC-202603-051-563', N'2027-02-17 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (100, 51, N'LOT-KFC-202603-051-871', N'2026-04-12 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (101, 52, N'LOT-KFC-202603-052-926', N'2026-06-25 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (102, 52, N'LOT-KFC-202603-052-546', N'2026-12-13 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (103, 52, N'LOT-KFC-202603-052-684', N'2027-01-20 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (104, 53, N'LOT-KFC-202603-053-837', N'2026-05-05 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (105, 53, N'LOT-KFC-202603-053-399', N'2027-02-20 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (106, 54, N'LOT-KFC-202603-054-505', N'2027-03-16 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (107, 54, N'LOT-KFC-202603-054-743', N'2026-12-06 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (108, 55, N'LOT-KFC-202603-055-895', N'2026-09-22 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (109, 55, N'LOT-KFC-202603-055-738', N'2027-03-01 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (110, 56, N'LOT-KFC-202603-056-546', N'2026-07-04 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (111, 56, N'LOT-KFC-202603-056-537', N'2027-02-09 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (112, 57, N'LOT-KFC-202603-057-593', N'2026-12-01 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (113, 57, N'LOT-KFC-202603-057-958', N'2026-10-10 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (114, 57, N'LOT-KFC-202603-057-895', N'2026-04-11 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (115, 58, N'LOT-KFC-202603-058-802', N'2026-12-24 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (116, 58, N'LOT-KFC-202603-058-148', N'2026-06-30 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (117, 58, N'LOT-KFC-202603-058-375', N'2026-09-25 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (118, 59, N'LOT-KFC-202603-059-252', N'2027-03-01 03:58:25');
INSERT INTO [dbo].[product_lots]
    (id, product_id, lot_number, expiration_date)
VALUES
    (119, 60, N'LOT-KFC-202603-060-539', N'2027-01-23 03:58:25');
SET IDENTITY_INSERT [dbo].[product_lots] OFF;

SET IDENTITY_INSERT [dbo].[current_inventory] ON;
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (1, 1, 105, 1, 469, 51);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (2, 1, 7, 2, 479, 18);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (3, 2, 127, 4, 108, 10);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (4, 2, 3, 5, 463, 13);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (5, 2, 109, 6, 436, 8);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (6, 3, 51, 7, 437, 3);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (7, 4, 141, 10, 495, 10);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (8, 5, 103, 11, 399, 59);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (9, 5, 86, 12, 234, 35);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (10, 5, 75, 13, 341, 53);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (11, 6, 56, 14, 309, 46);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (12, 6, 4, 15, 462, 21);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (13, 7, 106, 16, 225, 29);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (14, 7, 36, 17, 121, 19);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (15, 9, 105, 20, 79, 12);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (16, 10, 74, 23, 464, 35);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (17, 11, 8, 24, 461, 53);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (18, 12, 78, 25, 242, 3);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (19, 13, 6, 26, 341, 53);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (20, 14, 68, 27, 312, 2);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (21, 15, 107, 28, 55, 8);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (22, 16, 5, 32, 230, 24);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (23, 19, 18, 37, 351, 35);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (24, 19, 48, 38, 87, 8);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (25, 20, 3, 39, 52, 8);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (26, 21, 78, 40, 65, 9);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (27, 23, 10, 46, 136, 11);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (28, 25, 22, 48, 336, 16);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (29, 26, 22, 50, 415, 6);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (30, 27, 37, 51, 243, 30);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (31, 27, 103, 52, 195, 28);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (32, 28, 74, 53, 370, 52);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (33, 28, 125, 54, 152, 5);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (34, 29, 120, 56, 161, 27);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (35, 30, 150, 57, 254, 33);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (36, 31, 80, 59, 231, 31);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (37, 32, 83, 62, 400, 18);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (38, 34, 46, 66, 349, 51);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (39, 35, 129, 68, 97, 12);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (40, 39, 96, 75, 138, 10);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (41, 39, 141, 76, 480, 31);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (42, 39, 94, 77, 304, 25);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (43, 40, 33, 78, 470, 31);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (44, 42, 141, 80, 90, 11);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (45, 42, 140, 81, 354, 63);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (46, 44, 71, 83, 455, 60);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (47, 45, 137, 85, 360, 55);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (48, 45, 49, 86, 446, 60);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (49, 46, 49, 87, 148, 10);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (50, 46, 138, 89, 237, 34);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (51, 47, 21, 91, 341, 38);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (52, 49, 107, 93, 193, 10);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (53, 49, 7, 94, 63, 0);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (54, 49, 115, 95, 131, 17);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (55, 50, 72, 97, 117, 5);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (56, 51, 88, 99, 219, 3);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (57, 52, 2, 101, 262, 7);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (58, 52, 8, 102, 465, 93);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (59, 52, 120, 103, 397, 49);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (60, 53, 93, 104, 319, 0);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (61, 54, 31, 107, 257, 7);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (62, 55, 22, 108, 257, 0);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (63, 56, 91, 110, 109, 17);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (64, 57, 29, 113, 440, 74);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (65, 57, 29, 114, 493, 87);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (66, 58, 22, 115, 100, 12);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (67, 58, 11, 117, 129, 25);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (68, 59, 151, 118, 240, 29);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (69, 61, 135, NULL, 882, 41);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (70, 63, 100, NULL, 281, 20);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (71, 64, 116, NULL, 864, 67);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (72, 65, 51, NULL, 406, 0);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (73, 66, 151, NULL, 654, 26);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (74, 69, 38, NULL, 590, 43);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (75, 70, 22, NULL, 308, 23);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (76, 71, 134, NULL, 164, 4);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (77, 72, 55, NULL, 158, 9);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (78, 73, 5, NULL, 880, 71);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (79, 74, 138, NULL, 419, 2);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (80, 77, 7, NULL, 462, 39);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (81, 78, 49, NULL, 567, 9);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (82, 80, 112, NULL, 467, 28);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (83, 81, 91, NULL, 432, 29);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (84, 82, 58, NULL, 550, 11);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (85, 83, 13, NULL, 84, 2);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (86, 84, 71, NULL, 923, 46);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (87, 86, 59, NULL, 368, 25);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (88, 87, 30, NULL, 166, 14);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (89, 88, 108, NULL, 858, 32);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (90, 89, 145, NULL, 260, 19);
INSERT INTO [dbo].[current_inventory]
    (id, product_id, location_id, lot_id, quantity, reserved_quantity)
VALUES
    (91, 90, 148, NULL, 169, 9);
SET IDENTITY_INSERT [dbo].[current_inventory] OFF;


-- NEW: Populate product_warehouses
SET IDENTITY_INSERT [dbo].[product_warehouses] ON;
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (1, 2, 11, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (2, 3, 18, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (3, 7, 9, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (4, 14, 6, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (5, 16, 5, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (6, 17, 24, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (7, 24, 21, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (8, 25, 1, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (9, 26, 7, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (10, 27, 7, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (11, 28, 12, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (12, 29, 14, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (13, 31, 10, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (14, 33, 8, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (15, 35, 8, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (16, 38, 7, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (17, 39, 11, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (18, 40, 1, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (19, 43, 21, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (20, 44, 5, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (21, 45, 23, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (22, 46, 17, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (23, 48, 7, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (24, 49, 12, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (25, 50, 5, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (26, 51, 17, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (27, 52, 3, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (28, 53, 8, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (29, 56, 8, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (30, 57, 4, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (31, 58, 16, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (32, 60, 17, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (33, 61, 1, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (34, 62, 1, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (35, 64, 18, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (36, 65, 20, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (37, 66, 11, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (38, 68, 18, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (39, 70, 3, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (40, 77, 2, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (41, 78, 14, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (42, 79, 21, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (43, 80, 5, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (44, 81, 10, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (45, 82, 2, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (46, 85, 14, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (47, 87, 2, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (48, 89, 14, 1);
INSERT INTO [dbo].[product_warehouses] (id, product_id, warehouse_id, is_active) VALUES (49, 90, 6, 1);
SET IDENTITY_INSERT [dbo].[product_warehouses] OFF;

-- REFACTORED: reordering_rules
SET IDENTITY_INSERT [dbo].[reordering_rules] ON;
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (1, 1, 33, 103, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (2, 2, 36, 133, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (3, 3, 19, 222, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (4, 4, 46, 221, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (5, 5, 21, 226, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (6, 6, 45, 176, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (7, 7, 37, 247, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (8, 8, 33, 109, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (9, 9, 15, 131, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (10, 10, 44, 236, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (11, 11, 27, 117, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (12, 12, 22, 250, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (13, 13, 29, 127, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (14, 14, 27, 219, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (15, 15, 11, 270, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (16, 16, 50, 220, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (17, 17, 41, 295, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (18, 18, 15, 234, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (19, 19, 34, 224, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (20, 20, 28, 155, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (21, 21, 27, 175, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (22, 22, 11, 264, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (23, 23, 12, 160, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (24, 24, 40, 172, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (25, 25, 34, 206, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (26, 26, 45, 157, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (27, 27, 16, 271, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (28, 28, 19, 129, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (29, 29, 23, 167, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (30, 30, 49, 300, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (31, 31, 22, 270, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (32, 32, 31, 240, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (33, 33, 47, 139, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (34, 34, 27, 179, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (35, 35, 38, 175, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (36, 36, 28, 236, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (37, 37, 43, 127, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (38, 38, 47, 264, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (39, 39, 34, 140, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (40, 40, 43, 167, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (41, 41, 19, 220, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (42, 42, 26, 227, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (43, 43, 41, 162, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (44, 44, 18, 128, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (45, 45, 22, 294, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (46, 46, 47, 212, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (47, 47, 33, 172, N'Manual', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (48, 48, 36, 135, N'Auto', 1, N'2026-03-25 03:58:25');
INSERT INTO [dbo].[reordering_rules] (id, product_warehouse_id, min_qty, max_qty, trigger_type, is_active, created_at) VALUES (49, 49, 27, 138, N'Auto', 1, N'2026-03-25 03:58:25');
SET IDENTITY_INSERT [dbo].[reordering_rules] OFF;

GO


    GO
