using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Orders.Application.Contracts;

public sealed record OrderItemInfo(ProductId ProductId, int Quantity, Money Price);
public sealed record OrderInfo(Guid Id, string Number, CustomerId Customer, DateTimeOffset CreatedAt,
    string Status, IReadOnlyList<OrderItemInfo> Lines);

public interface IOrdersQuery
{
    Task<IReadOnlyList<OrderInfo>> ListAsync(CancellationToken token = default);
}
