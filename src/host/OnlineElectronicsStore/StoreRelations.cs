using Microsoft.EntityFrameworkCore;
using OnlineElectronicsStore.Catalog.Domain;
using OnlineElectronicsStore.Customers.Domain;
using OnlineElectronicsStore.Orders.Domain;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;

namespace OnlineElectronicsStore;

internal sealed class StoreRelations : IModelBuilderContributor
{
    public void Contribute(ModelBuilder builder)
    {
        builder.Entity<Order>().HasOne<Customer>().WithMany()
            .HasForeignKey(order => order.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrderLine>().HasOne<Product>().WithMany()
            .HasForeignKey(line => line.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
