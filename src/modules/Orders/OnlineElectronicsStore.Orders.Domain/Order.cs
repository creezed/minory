using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Orders.Domain;

public enum OrderStatus { New, Confirmed, Fulfilled, Cancelled }

public sealed class Order
{
    public Guid Id { get; set; }
    public string Number { get; set; } = "";
    public CustomerId CustomerId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public OrderStatus Status { get; set; }
    public List<OrderLine> Lines { get; set; } = [];

    public static OrderStatus[] NextStatuses(OrderStatus current) => current switch
    {
        OrderStatus.New => [OrderStatus.Confirmed, OrderStatus.Cancelled],
        OrderStatus.Confirmed => [OrderStatus.Fulfilled, OrderStatus.Cancelled],
        _ => [],
    };
}

public sealed class OrderLine
{
    public Guid OrderId { get; set; }
    public ProductId ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public Currency Currency { get; set; }
}
