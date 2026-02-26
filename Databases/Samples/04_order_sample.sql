USE [OJTSP26_order];
GO

INSERT INTO [Orders] ([store_id], [created_by], [status], [total_amount], [moq_compliant], [mov_compliant], [credit_check_passed], [priority_level], [estimated_delivery_date], [actual_delivery_date], [created_at], [updated_at])
VALUES 
(1, 7, 'Delivered', 1250.00, 1, 1, 1, 'Normal', '2024-01-22', '2024-01-22', '2024-01-20 10:00:00', '2024-01-22 16:30:00'),
(2, 8, 'Shipped', 980.00, 1, 1, 1, 'Normal', '2024-01-26', '2024-01-26', '2024-01-25 11:00:00', '2024-01-25 15:45:00'),
(3, 7, 'Processing', 1450.00, 1, 1, 1, 'High', '2024-02-03', NULL, '2024-02-01 14:00:00', '2024-02-01 14:00:00'),
(4, 8, 'Draft', 750.00, 0, 1, 0, 'Normal', NULL, NULL, '2024-02-05 09:30:00', '2024-02-05 09:30:00'),
(5, 7, 'Submitted', 1680.00, 1, 1, 1, 'Normal', '2024-02-08', NULL, '2024-02-06 13:15:00', '2024-02-06 13:15:00');

INSERT INTO [OrderItems] ([order_id], [product_id], [quantity], [price])
VALUES 
(1, 1, 50, 10.00),
(1, 2, 30, 8.50),
(1, 3, 100, 3.00),
(2, 1, 40, 10.00),
(2, 5, 200, 1.50),
(2, 6, 10, 8.00),
(3, 1, 75, 10.00),
(3, 2, 50, 8.50),
(3, 3, 150, 3.00),
(3, 4, 20, 5.00),
(4, 5, 100, 1.50),
(5, 1, 100, 10.00),
(5, 2, 60, 8.50),
(5, 3, 200, 3.00);

INSERT INTO [OrderReceipts] ([order_id], [received_by], [received_at], [status])
VALUES 
(1, 7, '2024-01-22 10:30:00', 'Complete'),
(3, 7, '2024-02-02 09:00:00', 'Pending'),
(5, 8, '2024-02-06 14:00:00', 'Pending');

INSERT INTO [OrderChangeRequests] ([order_id], [requested_by], [type], [reason], [status], [approved_by])
VALUES 
(4, 8, 'Quantity Change', 'Need to increase quantity to meet MOQ requirements', 'Pending', NULL),
(5, 7, 'Priority Change', 'Urgent need for weekend stock', 'Approved', 5);

INSERT INTO [OrderStatusHistory] ([order_id], [old_status], [new_status], [changed_by], [changed_at])
VALUES 
(1, 'Draft', 'Submitted', 7, '2024-01-20 10:05:00'),
(1, 'Submitted', 'Processing', 5, '2024-01-20 10:30:00'),
(1, 'Processing', 'Ready to Ship', 5, '2024-01-21 14:00:00'),
(1, 'Ready to Ship', 'Shipped', 5, '2024-01-22 08:00:00'),
(1, 'Shipped', 'Delivered', 7, '2024-01-22 16:30:00'),
(2, 'Draft', 'Submitted', 8, '2024-01-25 11:05:00'),
(2, 'Submitted', 'Processing', 5, '2024-01-25 11:30:00'),
(2, 'Processing', 'Ready to Ship', 5, '2024-01-25 16:00:00'),
(2, 'Ready to Ship', 'Shipped', 5, '2024-01-25 16:30:00');

INSERT INTO [OrderValidationLogs] ([order_id], [validation_type], [validation_result], [validation_details], [validated_at])
VALUES 
(1, 'Inventory Check', 'Passed', 'All items available in warehouse', '2024-01-20 10:10:00'),
(1, 'Credit Check', 'Passed', 'Store has sufficient credit limit', '2024-01-20 10:10:00'),
(1, 'MOQ Check', 'Passed', 'All items meet minimum order quantity', '2024-01-20 10:10:00'),
(2, 'Inventory Check', 'Passed', 'All items available in warehouse', '2024-01-25 11:10:00'),
(2, 'Credit Check', 'Passed', 'Store has sufficient credit limit', '2024-01-25 11:10:00'),
(4, 'MOQ Check', 'Failed', 'Product 5 quantity below minimum order quantity', '2024-02-05 09:35:00'),
(4, 'Credit Check', 'Failed', 'Store credit limit exceeded', '2024-02-05 09:35:00'),
(5, 'Inventory Check', 'Passed', 'All items available in warehouse', '2024-02-06 13:20:00'),
(5, 'Credit Check', 'Passed', 'Store has sufficient credit limit', '2024-02-06 13:20:00'),
(5, 'MOQ Check', 'Passed', 'All items meet minimum order quantity', '2024-02-06 13:20:00');