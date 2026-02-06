USE [OJTSP26_identity];
GO

/* ================= RESET DATA ================= */
DELETE FROM [Users];
DELETE FROM [Roles];

DBCC CHECKIDENT ('Roles', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);
GO

/* ================= INSERT ROLES (NO DUPLICATE) ================= */
IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Administrator')
INSERT INTO [Roles] ([name]) VALUES ('Administrator');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Headquarter')
INSERT INTO [Roles] ([name]) VALUES ('Headquarter');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Franchise Owner')
INSERT INTO [Roles] ([name]) VALUES ('Franchise Owner');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Warehouse Manager')
INSERT INTO [Roles] ([name]) VALUES ('Warehouse Manager');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Warehouse Staff')
INSERT INTO [Roles] ([name]) VALUES ('Warehouse Staff');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Store Manager')
INSERT INTO [Roles] ([name]) VALUES ('Store Manager');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Finance Manager')
INSERT INTO [Roles] ([name]) VALUES ('Finance Manager');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Finance Staff')
INSERT INTO [Roles] ([name]) VALUES ('Finance Staff');

IF NOT EXISTS (SELECT 1 FROM Roles WHERE name = 'Guest')
INSERT INTO [Roles] ([name]) VALUES ('Guest');
GO

/* ================= INSERT USERS (FK SAFE) ================= */

INSERT INTO [Users] ([username], [email], [password_hash], [role_id], [status], [created_at])
VALUES 
('admin', 'admin@kfc-system.com', 'hashed_password_admin_001', (SELECT id FROM Roles WHERE name='Administrator'), 'Active', '2023-01-01 09:00:00'),
('hq_user1', 'john.hq@kfc.com', 'hashed_password_hq_001', (SELECT id FROM Roles WHERE name='Headquarter'), 'Active', '2023-02-15 10:30:00'),
('franchise1', 'nguyen.van.a@kfc-franchise.com', 'hashed_password_fo_001', (SELECT id FROM Roles WHERE name='Franchise Owner'), 'Active', '2023-03-10 14:20:00'),
('franchise2', 'tran.thi.b@kfc-franchise.com', 'hashed_password_fo_002', (SELECT id FROM Roles WHERE name='Franchise Owner'), 'Active', '2023-04-05 11:45:00'),
('warehouse_mgr', 'le.van.c@kfc-warehouse.com', 'hashed_password_wm_001', (SELECT id FROM Roles WHERE name='Warehouse Manager'), 'Active', '2023-02-20 08:15:00'),
('warehouse_staff1', 'pham.van.d@kfc-warehouse.com', 'hashed_password_ws_001', (SELECT id FROM Roles WHERE name='Warehouse Staff'), 'Active', '2023-05-12 09:30:00'),
('store_mgr1', 'hoang.thi.e@kfc-store1.com', 'hashed_password_sm_001', (SELECT id FROM Roles WHERE name='Store Manager'), 'Active', '2023-06-08 13:10:00'),
('store_mgr2', 'vu.van.f@kfc-store2.com', 'hashed_password_sm_002', (SELECT id FROM Roles WHERE name='Store Manager'), 'Active', '2023-07-22 16:45:00'),
('finance_mgr', 'ngo.thi.g@kfc-finance.com', 'hashed_password_fm_001', (SELECT id FROM Roles WHERE name='Finance Manager'), 'Active', '2023-03-15 12:00:00'),
('finance_staff1', 'bui.van.h@kfc-finance.com', 'hashed_password_fs_001', (SELECT id FROM Roles WHERE name='Finance Staff'), 'Active', '2023-08-10 10:20:00');

PRINT '=== IDENTITY SAMPLE OK ===';
