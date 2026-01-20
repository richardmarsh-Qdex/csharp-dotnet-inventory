using InventoryManagement.Models;

namespace InventoryManagement.Services;

public interface IInventoryService
{
    Task<InventoryTransaction> AddStockAsync(int productId, int quantity, string reason);
    Task<InventoryTransaction> RemoveStockAsync(int productId, int quantity, string reason);
    Task<List<InventoryTransaction>> GetTransactionHistoryAsync(int productId);
}
