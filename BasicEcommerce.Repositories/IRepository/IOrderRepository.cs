using BasicEcommerce.Models.Order;
using BasicEcommerce.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order> GetOrderWithItemsAsync(int id);
    Task<IEnumerable<Order>> GetAllOrdersWithItemsAsync();
}
