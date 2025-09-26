using BasicEcommerce.DataAccess.Data;
using BasicEcommerce.Models.Order;
using BasicEcommerce.Repositories;
using Microsoft.EntityFrameworkCore;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    private readonly BasicCommerceDbContext _db;

    public OrderRepository(BasicCommerceDbContext db) : base(db)
    {
        _db = db;
    }

    public async Task<Order> GetOrderWithItemsAsync(int id)
    {
        return await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<Order>> GetAllOrdersWithItemsAsync()
    {
        return await _db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ToListAsync();
    }
}
