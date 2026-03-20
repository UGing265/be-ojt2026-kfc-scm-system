using Inventory.Application.DTOs.Dashboard;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Common.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardTrendResponseDto> GetInventoryTrendAsync(DateTime startDate, DateTime endDate, IEnumerable<int>? warehouseIds = null)
        {
            string typeReceipt = StockDocumentType.PurchaseOrder.ToString(); 
            string typeSale = StockDocumentType.SaleOrder.ToString();       
            string typeScrap = "scrap_order";                                
            string typeTransfer = StockDocumentType.TransferOrder.ToString(); 
            string typeAdjustment = StockDocumentType.Adjustment.ToString(); // "Adjustment"

            // 1. Fetch COMPLETED documents via Repository for Trend
            var trendDocsRaw = await _unitOfWork.StockDocument.GetDashboardTrendDataAsync(startDate, endDate);
            
            var completedDocs = trendDocsRaw
                .Where(t => t.CompletedAt.HasValue && 
                           (t.Status == "Completed" || t.Status == "done" || t.Status == "Done"))
                .Select(t => new
                {
                    Type = t.DocumentType,
                    CompletedAt = t.CompletedAt!.Value,
                    ToWarehouseId = t.ToLocation != null ? (int?)t.ToLocation.WarehouseId : null,
                    FromWarehouseId = t.FromLocation != null ? (int?)t.FromLocation.WarehouseId : null
                }).ToList();

            // 2. Fetch PENDING & NO-DATE documents via Repository (where CompletedAt is NULL)
            var pendingRaw = await _unitOfWork.StockDocument.GetDashboardPendingDataAsync();
            
            var allNullDateDocs = pendingRaw.Select(t => new
            {
                Type = t.DocumentType,
                Status = t.Status,
                ToWarehouseId = t.ToLocation != null ? (int?)t.ToLocation.WarehouseId : null,
                FromWarehouseId = t.FromLocation != null ? (int?)t.FromLocation.WarehouseId : null
            }).ToList();

            // Filter in-memory by warehouse IDs if provided
            if (warehouseIds != null && warehouseIds.Any())
            {
                var idSet = warehouseIds.ToHashSet();
                completedDocs = completedDocs.Where(t => 
                    (t.ToWarehouseId.HasValue && idSet.Contains(t.ToWarehouseId.Value)) || 
                    (t.FromWarehouseId.HasValue && idSet.Contains(t.FromWarehouseId.Value))).ToList();
                    
                allNullDateDocs = allNullDateDocs.Where(t => 
                    (t.ToWarehouseId.HasValue && idSet.Contains(t.ToWarehouseId.Value)) || 
                    (t.FromWarehouseId.HasValue && idSet.Contains(t.FromWarehouseId.Value))).ToList();
            }

            // --- Categorization ---
            var pendingDocsData = allNullDateDocs.ToList();
            var noDateDocsData = allNullDateDocs.Where(t => 
                !string.IsNullOrEmpty(t.Status) && 
                (t.Status.Trim().Equals("Confirmed", StringComparison.OrdinalIgnoreCase) || 
                 t.Status.Trim().Equals("done", StringComparison.OrdinalIgnoreCase))).ToList();

            // Generate daily trend
            var dateRange = Enumerable.Range(0, (int)(endDate.Date - startDate.Date).TotalDays + 1)
                .Select(d => startDate.Date.AddDays(d))
                .ToList();

            var trend = dateRange.Select(date =>
            {
                var onDate = completedDocs.Where(t => t.CompletedAt.Date == date).ToList();

                var receiptCount = onDate.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeReceipt, StringComparison.OrdinalIgnoreCase));
                var saleOrderCount = onDate.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeSale, StringComparison.OrdinalIgnoreCase));
                var scrapOrderCount = onDate.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeScrap, StringComparison.OrdinalIgnoreCase));
                var transferOrderCount = onDate.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeTransfer, StringComparison.OrdinalIgnoreCase));
                var adjustmentCount = onDate.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeAdjustment, StringComparison.OrdinalIgnoreCase));

                var dow = date.DayOfWeek;
                var dayOfWeekVi = dow == DayOfWeek.Sunday ? "CN" : "T" + ((int)dow + 1);

                return new InventoryTrendItemDto
                {
                    Date = date.ToString("yyyy-MM-dd"),
                    DayOfWeek = dayOfWeekVi,
                    ReceiptCount = receiptCount,
                    SaleOrderCount = saleOrderCount,
                    ScrapOrderCount = scrapOrderCount,
                    TransferOrderCount = transferOrderCount,
                    AdjustmentCount = adjustmentCount,
                    TotalInbound = receiptCount,
                    TotalOutbound = saleOrderCount + scrapOrderCount + transferOrderCount // Not including adjustment as per user request
                };
            }).ToList();

            // Generate Pending Summary
            var pendingSummary = new PendingSummaryDto
            {
                Receipt = pendingDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeReceipt, StringComparison.OrdinalIgnoreCase)),
                SaleOrder = pendingDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeSale, StringComparison.OrdinalIgnoreCase)),
                ScrapOrder = pendingDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeScrap, StringComparison.OrdinalIgnoreCase)),
                TransferOrder = pendingDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeTransfer, StringComparison.OrdinalIgnoreCase)),
                Adjustment = pendingDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeAdjustment, StringComparison.OrdinalIgnoreCase))
            };

            // Generate NoDate Summary
            var noDateSummary = new NoDateSummaryDto
            {
                Receipt = noDateDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeReceipt, StringComparison.OrdinalIgnoreCase)),
                SaleOrder = noDateDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeSale, StringComparison.OrdinalIgnoreCase)),
                ScrapOrder = noDateDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeScrap, StringComparison.OrdinalIgnoreCase)),
                TransferOrder = noDateDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeTransfer, StringComparison.OrdinalIgnoreCase)),
                Adjustment = noDateDocsData.Count(t => !string.IsNullOrEmpty(t.Type) && t.Type.Trim().Equals(typeAdjustment, StringComparison.OrdinalIgnoreCase))
            };

            return new DashboardTrendResponseDto
            {
                Trend = trend,
                Pending = pendingSummary,
                NoDate = noDateSummary
            };
        }
    }
}
