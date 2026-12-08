using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Orders.Application;
using OnlineElectronicsStore.Orders.Application.Contracts;
using OnlineElectronicsStore.Orders.Domain;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Orders.Infrastructure;

internal sealed class OrdersModel : IModelBuilderContributor
{
    public void Contribute(ModelBuilder model)
    {
        var orders = model.Entity<Order>();
        orders.ToTable("Orders");
        orders.HasIndex(order => order.Number).IsUnique();
        orders.Property(order => order.CustomerId).HasConversion(id => id.Value, value => new CustomerId(value));
        orders.Property(order => order.Status).IsConcurrencyToken();
        orders.HasMany(order => order.Lines).WithOne().HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);

        var lines = model.Entity<OrderLine>();
        lines.ToTable("OrderLines");
        lines.HasKey(item => new { item.OrderId, item.ProductId });
        lines.Property(item => item.ProductId).HasConversion(id => id.Value, value => new ProductId(value));
        for (var index = 1; index <= 30; index++)
        {
            var id = Seed(4, index);
            orders.HasData(new
            {
                Id = id,
                Number = $"ЗК-{index:D3}",
                CustomerId = new CustomerId(Seed(1, (index - 1) % 20 + 1)),
                CreatedAt = new DateTimeOffset(2026, 1, index, 10, 0, 0, TimeSpan.Zero),
                Status = (OrderStatus)((index - 1) % 4),
            });

            lines.HasData(new OrderLine { OrderId = id, ProductId = new ProductId(Seed(3, index)),
                Quantity = 1 + index % 2, UnitPrice = 3990 + index * 480m, Currency = Currency.Rub });
            lines.HasData(new OrderLine { OrderId = id, ProductId = new ProductId(Seed(3, index + 30)),
                Quantity = 1, UnitPrice = 2300 + index * 150m, Currency = Currency.Rub });
        }
    }

    private static Guid Seed(int prefix, int count) => new($"{prefix}0000000-0000-0000-0000-{count:D12}");
}

internal sealed class OrdersRepository(IDbContextFactory<AppDbContext> factory) : IOrdersRepository
{
    public Task<IReadOnlyList<OrderInfo>> ListAsync(CancellationToken token)
        => WorkAsync<IReadOnlyList<OrderInfo>>(async db =>
        {
            var orders = await db.Set<Order>().AsNoTracking().Include(order => order.Lines).ToListAsync(token);
            return orders.OrderByDescending(order => order.CreatedAt).Select(order =>
                new OrderInfo(order.Id, order.Number, order.CustomerId, order.CreatedAt, order.Status.ToString(),
                    order.Lines.Select(item => new OrderItemInfo(item.ProductId, item.Quantity,
                        new Money(item.UnitPrice, item.Currency))).ToArray())).ToArray();
        }, token);

    public Task<Result> InsertAsync(Order order, CancellationToken token)
        => WorkAsync(async db =>
        {
            db.Add(order);
            try
            {
                await db.SaveChangesAsync(token);
                return Result.Success();
            }
            catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteExtendedErrorCode: 787 or 1811 })
            {
                return Result.Failure(Error.Conflict("Покупатель или товар уже удалён."));
            }
        }, token);

    public Task<Result> ChangeStatusAsync(Guid id, OrderStatus status, CancellationToken token)
        => WorkAsync(async db =>
        {
            var order = await db.Set<Order>().FindAsync([id], token);
            if (order is null)
                return Result.Failure(Error.NotFound("Заказ не найден."));
            if (!Order.NextStatuses(order.Status).Contains(status))
                return Result.Failure(Error.Conflict("Этот переход статуса недоступен."));

            order.Status = status;
            try
            {
                await db.SaveChangesAsync(token);
                return Result.Success();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result.Failure(Error.Conflict("Статус заказа уже изменился."));
            }
        }, token);

    private Task<T> WorkAsync<T>(Func<AppDbContext, Task<T>> operation, CancellationToken token)
        => Task.Run(async () =>
        {
            await using var db = await factory.CreateDbContextAsync(token);
            return await operation(db);
        }, token);
}
