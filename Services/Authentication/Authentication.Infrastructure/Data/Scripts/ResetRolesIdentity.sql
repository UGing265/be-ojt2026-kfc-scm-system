-- =============================================
-- Reset Roles table identity so next insert gets Id = 1
-- Run this when the Roles table is empty (or after clearing role data)
-- =============================================

-- Reseed: next identity value will be 1
DBCC CHECKIDENT ('Roles', RESEED, 0);
GO
