public interface IOrderService
{
    Task<Order> CreateOrderAsync(CreateOrderDto dto);
    Task<List<Order>> GetOrdersAsync();
}