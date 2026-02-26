USE [OJTSP26_feedback];
GO

INSERT INTO [SystemFeedback] ([sent_by], [description])
VALUES 
(7, 'The new ordering interface is much more intuitive than previous system. Great job on redesign!'),
(8, 'Would be helpful to have real-time inventory visibility across all warehouses to make better ordering decisions.'),
(7, 'Mobile app would be very useful for field operations and urgent order management.'),
(2, 'Dashboard analytics provide excellent insights for strategic planning at headquarters level.'),
(9, 'Credit management workflow is efficient and automated risk assessments are accurate.');

INSERT INTO [OrderFeedback] ([order_id], [store_manager_id], [feedback_type], [severity], [content], [resolved], [resolved_by], [resolved_at], [created_at])
VALUES 
(1, 7, 'Delivery', 'Low', 'Delivery arrived on time and products were in excellent condition', 1, 5, '2024-01-23 09:00:00', '2024-01-22 17:00:00'),
(2, 8, 'Quality', 'Medium', 'Some chicken wings were slightly smaller than expected but still acceptable quality', 1, 5, '2024-01-27 14:30:00', '2024-01-26 16:00:00'),
(3, 7, 'Packaging', 'Low', 'Packaging was secure and maintained proper temperature throughout delivery', 0, NULL, NULL, '2024-02-01 15:00:00'),
(5, 7, 'Service', 'Low', 'Order processing was faster than expected - very satisfied with the speed', 1, 5, '2024-02-02 10:00:00', '2024-02-01 11:00:00'),
(5, 7, 'System', 'Low', 'Order confirmation notifications could be more detailed with expected delivery time windows', 1, 1, '2024-02-07 11:00:00', '2024-02-06 14:00:00'),
(4, 8, 'Process', 'Medium', 'Cancellation process was smooth but refund took longer than expected', 1, 9, '2024-02-04 09:00:00', '2024-02-03 13:00:00');