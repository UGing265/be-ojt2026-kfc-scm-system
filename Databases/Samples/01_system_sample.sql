USE [OJTSP26_system];
GO

INSERT INTO [SystemMaintenance] ([started_by], [start_time], [end_time], [reason], [affected_modules], [maintenance_mode], [notification_sent], [created_at])
VALUES 
(1, '2024-01-15 02:00:00', '2024-01-15 04:30:00', 'Database optimization and index rebuild', 'Inventory, Orders, Finance', 'Scheduled', 1, '2024-01-15 01:45:00'),
(1, '2024-02-10 01:00:00', '2024-02-10 02:15:00', 'Security patch deployment', 'Authentication, Authorization', 'Emergency', 1, '2024-02-09 23:30:00'),
(1, '2024-03-05 03:00:00', NULL, 'Server hardware upgrade', 'All modules', 'Scheduled', 1, '2024-03-04 16:00:00');

INSERT INTO [NotificationLogs] ([recipient_id], [channel], [event_type], [content], [status], [created_at])
VALUES 
(2, 'Email', 'MaintenanceScheduled', 'System maintenance scheduled for Jan 15, 2024 from 2:00 AM to 4:30 AM', 'Sent', '2024-01-14 10:00:00'),
(3, 'Email', 'MaintenanceScheduled', 'System maintenance scheduled for Jan 15, 2024 from 2:00 AM to 4:30 AM', 'Sent', '2024-01-14 10:00:00'),
(4, 'Email', 'MaintenanceCompleted', 'System maintenance has been completed successfully', 'Sent', '2024-01-15 04:35:00'),
(5, 'SMS', 'EmergencyMaintenance', 'Emergency maintenance scheduled for Feb 10, 2024 at 1:00 AM', 'Sent', '2024-02-09 23:30:00'),
(6, 'Email', 'OrderStatusChanged', 'Your order #1001 has been shipped', 'Delivered', '2024-01-20 14:30:00'),
(7, 'Email', 'PaymentReminder', 'Payment due for order #1002 - Amount: $1,250.00', 'Sent', '2024-02-01 09:00:00'),
(8, 'Email', 'CreditLimitApproved', 'Your credit limit increase request has been approved', 'Delivered', '2024-02-15 11:00:00'),
(9, 'Email', 'InventoryAlert', 'Low stock alert for Chicken Breast', 'Sent', '2024-03-01 08:00:00'),
(10, 'Email', 'SystemUpdate', 'New features have been added to the ordering system', 'Sent', '2024-03-10 10:00:00'),
(2, 'Email', 'MaintenanceCompleted', 'Hardware upgrade completed successfully', 'Sent', '2024-03-06 06:00:00');