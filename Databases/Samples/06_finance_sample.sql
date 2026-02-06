USE [OJTSP26_finance];
GO

INSERT INTO [StoreCredit] ([store_id], [credit_limit], [used_amount], [available_credit], [status], [last_updated], [updated_by])
VALUES 
(1, 10000.00, 2140.00, 7860.00, 'Active', '2024-02-06 13:15:00', 9),
(2, 8000.00, 1300.00, 6700.00, 'Active', '2024-02-05 09:30:00', 9),
(3, 12000.00, 1450.00, 10550.00, 'Active', '2024-02-01 14:00:00', 9),
(4, 6000.00, 0.00, 6000.00, 'Active', '2024-01-30 15:20:00', 9),
(5, 9000.00, 1680.00, 7320.00, 'Active', '2024-02-06 13:15:00', 9);

INSERT INTO [CreditRequests] ([store_id], [requested_limit], [reason], [status], [approved_by])
VALUES 
(4, 8000.00, 'Increased demand during holiday season', 'Approved', 9),
(2, 10000.00, 'Expanding menu items requiring more inventory', 'Pending', NULL),
(3, 15000.00, 'Opening second store location', 'Rejected', 9);

INSERT INTO [CreditExceptions] ([order_id], [store_id], [approved_by], [decision], [comment], [created_at])
VALUES 
(4, 4, 9, 'Approved', 'One-time exception for emergency restocking', '2024-02-05 10:00:00'),
(5, 2, 9, 'Rejected', 'Order cancelled before processing', '2024-02-03 11:30:00');

INSERT INTO [Payments] ([store_id], [amount], [status], [confirmed_by], [created_at])
VALUES 
(1, 1250.00, 'Confirmed', 10, '2024-01-22 17:00:00'),
(2, 500.00, 'Pending', NULL, '2024-02-05 14:30:00'),
(3, 800.00, 'Confirmed', 10, '2024-01-28 16:00:00'),
(2, 650.00, 'Pending', NULL, '2024-02-06 09:15:00'),
(5, 1000.00, 'Confirmed', 10, '2024-02-05 15:30:00'),
(3, 650.00, 'Confirmed', 10, '2024-02-02 10:45:00'),
(1, 680.00, 'Pending', NULL, '2024-02-07 08:00:00');

INSERT INTO [PaymentStatusHistory] ([payment_id], [old_status], [new_status], [changed_by], [changed_at])
VALUES 
(1, 'Pending', 'Confirmed', 10, '2024-01-22 17:00:00'),
(2, 'Pending', 'Confirmed', 10, '2024-01-28 16:00:00'),
(3, 'Pending', 'Confirmed', 10, '2024-02-05 15:30:00'),
(4, 'Pending', 'Confirmed', 10, '2024-02-02 10:45:00');

INSERT INTO [CreditRiskAssessments] ([store_id], [risk_score], [risk_category], [overdue_days], [assessed_by], [created_at])
VALUES 
(1, 15, 'Low', 0, 9, '2024-01-31 09:00:00'),
(2, 35, 'Medium', 15, 9, '2024-02-05 14:00:00'),
(3, 10, 'Low', 0, 9, '2024-02-01 09:00:00'),
(4, 25, 'Low', 5, 9, '2024-02-06 09:00:00'),
(5, 20, 'Low', 0, 9, '2024-02-06 10:00:00');

INSERT INTO [AuditLogs] ([actor_id], [action], [entity_type], [entity_id], [old_value], [new_value], [is_critical_action], [ip_address], [user_agent], [session_id], [created_at])
VALUES 
(9, 'Credit Limit Updated', 'StoreCredit', 4, '6000.00', '8000.00', 1, '192.168.1.100', 'Mozilla/5.0', 'sess_123', '2024-02-05 10:30:00'),
(10, 'Payment Confirmed', 'Payments', 1, 'Pending', 'Confirmed', 1, '192.168.1.101', 'Mozilla/5.0', 'sess_124', '2024-01-22 17:00:00'),
(7, 'Order Created', 'Orders', 5, NULL, 'Submitted', 0, '192.168.2.50', 'Mozilla/5.0', 'sess_125', '2024-02-06 13:15:00'),
(9, 'Credit Request Approved', 'CreditRequests', 1, 'Pending', 'Approved', 1, '192.168.1.100', 'Mozilla/5.0', 'sess_126', '2024-02-04 11:45:00'),
(5, 'Inventory Adjusted', 'Inventory', 2, '160', '150', 1, '192.168.3.20', 'Mozilla/5.0', 'sess_127', '2024-02-05 09:30:00'),
(8, 'Order Cancelled', 'Orders', 5, 'Submitted', 'Cancelled', 1, '192.168.2.51', 'Mozilla/5.0', 'sess_128', '2024-02-03 11:30:00'),
(10, 'Payment Confirmed', 'Payments', 3, 'Pending', 'Confirmed', 1, '192.168.1.101', 'Mozilla/5.0', 'sess_129', '2024-02-05 15:30:00'),
(7, 'Order Received', 'Orders', 1, 'Delivered', 'Received', 0, '192.168.2.50', 'Mozilla/5.0', 'sess_130', '2024-01-22 16:30:00'),
(9, 'Risk Assessment', 'CreditRiskAssessments', 2, NULL, 'Medium', 1, '192.168.1.100', 'Mozilla/5.0', 'sess_131', '2024-02-05 14:00:00'),
(5, 'Stock Adjustment Approved', 'StockAdjustmentRequests', 1, 'Pending', 'Approved', 1, '192.168.3.20', 'Mozilla/5.0', 'sess_132', '2024-02-05 09:30:00');