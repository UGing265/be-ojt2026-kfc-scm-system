USE [OJTSP26_retail];
GO

INSERT INTO [Franchises] ([owner_id], [name], [status])
VALUES 
(3, 'KFC Hanoi Central', 'Active'),
(4, 'KFC Ho Chi Minh City Plaza', 'Active');

INSERT INTO [Stores] ([franchise_id], [name], [status])
VALUES 
(1, 'KFC Hanoi Old Quarter', 'Active'),
(1, 'KFC Hanoi West Lake', 'Active'),
(2, 'KFC HCMC District 1', 'Active'),
(2, 'KFC HCMC District 3', 'Active'),
(2, 'KFC HCMC Airport', 'Active');

INSERT INTO [StoreManagers] ([store_id], [user_id], [approved_by], [status])
VALUES 
(1, 7, 3, 'Approved'),
(2, 8, 4, 'Approved'),
(3, 7, 4, 'Pending'),
(4, 8, 4, 'Approved'),
(5, 7, 4, 'Approved');