USE [OJTSP26_identity]
GO
SET IDENTITY_INSERT [dbo].[Roles] ON

INSERT [dbo].[Roles]
    ([id], [name])
VALUES
    (1, N'Admin')
INSERT [dbo].[Roles]
    ([id], [name])
VALUES
    (2, N'Manager')
INSERT [dbo].[Roles]
    ([id], [name])
VALUES
    (3, N'Staff')
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON

INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (1, N'Admin', N'Admin@Warehouse-dev.com', N'FaiaXCU0/AcluTvYEjSkOu9xibAGLcV9h7sXU3ZPmng=', 1, N'Active', CAST(N'2026-03-11T11:13:29.760' AS DateTime), N'Nguyen Tran Gia Bao', N'0888109330', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (2, N'tranquangminh', N'minh.tran@warehousehub.vn', N'tWWNTWEdJyvxL1FSLSamG+FhMUOWrvg6n/n912wQLek=', 3, N'Active', CAST(N'2026-03-11T11:16:23.033' AS DateTime), N'Tran Quang Minh', N'0906688668', 3, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (3, N'nguyenlinh', N'linh.nguyen@logisticsvn.com', N'KUeOyCLaeyI3T6jAI1nxMK3u9ccJVMJ7onoXhSitRfE=', 2, N'Active', CAST(N'2026-03-11T11:16:33.777' AS DateTime), N'Nguyen Thi Linh', N'0915588775', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (4, N'phamvanhung', N'hung.pham@distributionhub.vn', N'wlYf4LyGkr87hhkyvQ7/zugXDczWiqb1L3TAR5C7h2s=', 3, N'Active', CAST(N'2026-03-11T11:16:39.127' AS DateTime), N'Pham Van Hung', N'0938866688', 5, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (5, N'lethithao', N'thao.le@storagecenter.vn', N'krldZpcY4DFmA2wCRCn9NAxvQ+BnvEZO2nx/zhNGxQw=', 2, N'Active', CAST(N'2026-03-11T11:17:16.387' AS DateTime), N'Le Thi Thao', N'0947755577', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (6, N'hoangminhduc', N'duc.hoang@warehousehub.vn', N'45iBE+mzSG3EzqedoNrF0m/I9w0pEzFWJolmm5MYs4A=', 3, N'Active', CAST(N'2026-03-11T11:17:27.357' AS DateTime), N'Hoang Minh Duc', N'0978866558', 9, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (7, N'phamngocthanh', N'thanh.pham@inventory.vn', N'NYvvHMAA+jRjzGw0Yhs4dYPr5yT6nDn64VHiYo5Mg8Y=', 3, N'Active', CAST(N'2026-03-11T11:17:35.830' AS DateTime), N'Pham Ngoc Thanh', N'0966688556', 10, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (8, N'vuminhtri', N'tri.vu@logisticscenter.vn', N'IZtFbgLd1WVoDfCN1NiITqV1RWWEhoHV9apAsHJYmTU=', 3, N'Active', CAST(N'2026-03-11T11:17:57.527' AS DateTime), N'Vu Minh Tri', N'0985577558', 12, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (9, N'dangthuyhang', N'hang.dang@warehousehub.vn', N'eUr4Y5T+oHkqfgiiQoFwppuQ6tBF6whUU4daXW4swIo=', 2, N'Active', CAST(N'2026-03-11T11:18:24.180' AS DateTime), N'Dang Thuy Hang', N'0926688662', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (10, N'nguyenkhanhlinh', N'linh.nguyen@distribution.vn', N'OaWCuuVnWXWqHpDP3e89VCR4hOF7QRrAWiaHR85sX08=', 2, N'Active', CAST(N'2026-03-11T11:18:30.900' AS DateTime), N'Nguyen Khanh Linh', N'0908855668', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (11, N'tranminhhoang', N'hoang.tran@inventoryhub.vn', N'iMGdtMb7z4oioAvMTrVmY71GC8xbBtbnYu4kA/8FowU=', 3, N'Active', CAST(N'2026-03-11T11:18:37.210' AS DateTime), N'Tran Minh Hoang', N'0916688556', 18, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (12, N'phamthuytrang', N'trang.pham@warehousehub.vn', N'821AexmljN+bd/LPqhStmOvMLJ6MSK7argWNRHVnmVI=', 2, N'Active', CAST(N'2026-03-11T11:20:12.870' AS DateTime), N'Pham Thuy Trang', N'0908866558', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (13, N'nguyenthithu', N'thu.nguyen@logisticsvn.com', N'quwxsrRREmjO5J0Xs4sJBYKy4wRlhKP8KysDgO+4B5M=', 3, N'Active', CAST(N'2026-03-11T11:20:18.383' AS DateTime), N'Nguyen Thi Thu', N'0916655886', 24, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (14, N'lethiminhchau', N'chau.le@distributionhub.vn', N'7HwxbuuMk/I2HGW2Is5+nLUuVDNLsENAhzdB8HwcHA8=', 3, N'Active', CAST(N'2026-03-11T11:20:22.527' AS DateTime), N'Le Thi Minh Chau', N'0938866556', 3, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (15, N'dangngoctram', N'tram.dang@storagecenter.vn', N'YcpvMgP8OYVvQcmq0ImjKn+Gt/Pcn8js356pc48Bw08=', 3, N'Active', CAST(N'2026-03-11T11:20:26.923' AS DateTime), N'Dang Ngoc Tram', N'0947755668', 5, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (16, N'buihuonggiang', N'giang.bui@warehousehub.vn', N'7/elirE1LpxDlzzkSOUUI6EIDP+C5c7rsdaa4sNCrC0=', 3, N'Active', CAST(N'2026-03-11T11:20:30.810' AS DateTime), N'Bui Huong Giang', N'0978865568', 9, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (17, N'tranthanhhuyen', N'huyen.tran@inventory.vn', N'j8CTIvVm9N9JQRwm5+44LHVTymTPbFkQTugf3JtkY9U=', 3, N'Active', CAST(N'2026-03-11T11:20:35.317' AS DateTime), N'Tran Thanh Huyen', N'0966688558', 10, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (18, N'phamminhanh', N'anh.pham@logisticscenter.vn', N'RPXye4j40c85k+FwV65DeLgAjKX6P3J0vIrtNEQzvmw=', 2, N'Active', CAST(N'2026-03-11T11:20:39.820' AS DateTime), N'Pham Minh Anh', N'0985577665', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (19, N'lethuylinh', N'linh.le@warehousehub.vn', N'u5OVnWqXk8TdrWlodnkDRR+hnxz6EmiF/g8m4K164V0=', 3, N'Active', CAST(N'2026-03-11T11:20:45.037' AS DateTime), N'Le Thuy Linh', N'0926688556', 12, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (20, N'nguyenhoangyen', N'yen.nguyen@distribution.vn', N'cZ6tRf7YQCJZ9UXajqJdTLV3eyi9QhLot7U+mHpMR9c=', 3, N'Active', CAST(N'2026-03-11T11:22:02.293' AS DateTime), N'Nguyen Hoang Yen', N'0908855662', 18, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (21, N'dangngocanh', N'anh.dang@inventoryhub.vn', N'a6tv/QnpfgqfTFI5uuHsBgh1iXcReYy3ScRZ2KpGO8w=', 3, N'Active', CAST(N'2026-03-11T11:22:09.073' AS DateTime), N'Dang Ngoc Anh', N'0916688558', 24, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (22, N'vuducthanh', N'thanh.vu@warehousehub.vn', N'1hqc77u/1IyHfCzFUTeNahwl7exed0D2p0l6nZpdpac=', 3, N'Active', CAST(N'2026-03-11T11:22:57.087' AS DateTime), N'Vu Duc Thanh', N'0938866558', 3, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (23, N'phamquanghuy', N'huy.pham@logisticsvn.com', N'3zDAX0ZCbPcEmb1qolosD43NDx8wOGTXnjtjbewpBGk=', 3, N'Active', CAST(N'2026-03-11T11:23:01.747' AS DateTime), N'Pham Quang Huy', N'0947755886', 5, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (24, N'lebaotran', N'tran.le@distributionhub.vn', N'd4DfAZiTB/HFcmxMcIRO9nC7EpZ8gP4BeyyYHZW5D4A=', 2, N'Active', CAST(N'2026-03-11T11:23:06.083' AS DateTime), N'Le Bao Tran', N'0978866552', NULL, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (25, N'nguyenkimlong', N'long.nguyen@storagecenter.vn', N'/iZJBrei6qNDExSPI1YKW+cNNhrjpjvpqJX47F/9dfM=', 3, N'Active', CAST(N'2026-03-11T11:23:10.573' AS DateTime), N'Nguyen Kim Long', N'0966688552', 9, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (26, N'dangthanhson', N'son.dang@warehousehub.vn', N'Sg9MY96vnThwdfMJnYX6ydza4Q/5vI09Fz+252GQ9UQ=', 3, N'Active', CAST(N'2026-03-11T11:23:17.447' AS DateTime), N'Dang Thanh Son', N'0985577556', 10, 1)
INSERT [dbo].[Users]
    ([id], [username], [email], [password_hash], [role_id], [status], [created_at], [fullname], [phone], [manager_id], [is_active_mail])
VALUES
    (27, N'nguyenhuynhdat', N'dat05@gmail.com', N'7X6yzA6u5JThPlQRtz3jM8bSePM0enEvO33KyLn9fXs=', 3, N'Pending', CAST(N'2026-03-15T07:06:26.943' AS DateTime), N'Nguyen Huynh Dat', N'0973218829', NULL, 0)
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
