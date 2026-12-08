using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.Customers.Application;
using OnlineElectronicsStore.Customers.Application.Contracts;
using OnlineElectronicsStore.Customers.Domain;
using OnlineElectronicsStore.Platform.Infrastructure.Persistence;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Customers.Infrastructure;

internal sealed class CustomersModel : IModelBuilderContributor
{
    public void Contribute(ModelBuilder modelBuilder)
    {
        var customer = modelBuilder.Entity<Customer>();
        customer.ToTable("Customers");
        customer.HasKey(c => c.Id);
        customer.Property(c => c.Id).HasConversion(id => id.Value, value => new CustomerId(value)).ValueGeneratedNever();
        customer.Property(c => c.Name).HasMaxLength(120);
        customer.Property(c => c.Email).HasMaxLength(254);
        customer.Property(c => c.Phone).HasMaxLength(40);

        string[] names =
        [
            "Алёна Воронцова", "Андрей Белов", "Анна Лебедева", "Артём Горин", "Валерия Соколова",
            "Виктор Орлов", "Дарья Власова", "Денис Котов", "Елена Смирнова", "Иван Ковалёв",
            "Ирина Никитина", "Константин Серов", "Мария Волкова", "Михаил Громов", "Наталья Морозова",
            "Олег Новиков", "Павел Кузнецов", "Светлана Романова", "Сергей Макаров", "Юлия Павлова",
        ];
        for (var index = 0; index < names.Length; index++)
        {
            var number = index + 1;
            customer.HasData(new
            {
                Id = new CustomerId(new Guid($"10000000-0000-0000-0000-{number:D12}")),
                Name = names[index],
                Email = $"customer{number:D2}@example.test",
                Phone = string.Empty,
            });
        }
    }
}

internal sealed class CustomerRepository(IDbContextFactory<AppDbContext> contextFactory) : ICustomerRepository
{
    public Task<IReadOnlyList<CustomerDetails>> ListAsync(CancellationToken cancellationToken)
        => Task.Run<IReadOnlyList<CustomerDetails>>(async () =>
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            return await Details(context.Set<Customer>().OrderBy(customer => customer.Name)).ToListAsync(cancellationToken);
        }, cancellationToken);

    public Task<CustomerDetails?> FindAsync(CustomerId id, CancellationToken cancellationToken)
        => Task.Run(async () =>
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            return await Details(context.Set<Customer>().Where(customer => customer.Id == id))
                .SingleOrDefaultAsync(cancellationToken);
        }, cancellationToken);

    public Task<bool> SaveAsync(Customer customer, bool isNew, CancellationToken cancellationToken)
        => Task.Run(async () =>
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            if (isNew)
                context.Add(customer);
            else
                context.Update(customer);

            try
            {
                await context.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateConcurrencyException) when (!isNew)
            {
                return false;
            }
        }, cancellationToken);

    public Task<Result> DeleteAsync(CustomerId id, CancellationToken cancellationToken)
        => Task.Run(async () =>
        {
            await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
            try
            {
                var count = await context.Set<Customer>().Where(customer => customer.Id == id)
                    .ExecuteDeleteAsync(cancellationToken);
                return count != 0 ? Result.Success() : Result.Failure(Error.NotFound("Покупатель уже удалён."));
            }
            catch (SqliteException exception) when (exception.SqliteExtendedErrorCode is 787 or 1811)
            {
                return Result.Failure(Error.Conflict("У покупателя есть заказы."));
            }
        }, cancellationToken);

    private static IQueryable<CustomerDetails> Details(IQueryable<Customer> customers)
        => customers.AsNoTracking()
            .Select(customer => new CustomerDetails(customer.Id, customer.Name, customer.Email, customer.Phone));
}
