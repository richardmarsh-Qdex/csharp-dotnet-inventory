using Microsoft.EntityFrameworkCore;
using InventoryManagement.Data;
using InventoryManagement.Models;

namespace InventoryManagement.Services;

public class InventoryService : IInventoryService
{
    private readonly InventoryContext _context;

    public InventoryService(InventoryContext context)
    {
        _context = context;
    }

    public async Task<InventoryTransaction> AddStockAsync(int productId, int quantity, string reason)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) throw new ArgumentException("Product not found");

        product.StockQuantity += quantity;

        var transaction = new InventoryTransaction
        {
            ProductId = productId,
            TransactionType = "IN",
            Quantity = quantity,
            Reason = reason
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<InventoryTransaction> RemoveStockAsync(int productId, int quantity, string reason)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) throw new ArgumentException("Product not found");
        if (product.StockQuantity < quantity) throw new InvalidOperationException("Insufficient stock");

        product.StockQuantity -= quantity;

        var transaction = new InventoryTransaction
        {
            ProductId = productId,
            TransactionType = "OUT",
            Quantity = quantity,
            Reason = reason
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<List<InventoryTransaction>> GetTransactionHistoryAsync(int productId)
    {
        return await _context.Transactions
            .Where(t => t.ProductId == productId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();
    }
}
