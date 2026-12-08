using System.Net.Mail;
using OnlineElectronicsStore.BuildingBlocks.Domain;
using OnlineElectronicsStore.SharedKernel;

namespace OnlineElectronicsStore.Customers.Domain;

public sealed class Customer : Entity<CustomerId>
{
    private Customer(CustomerId id) : base(id) { }

    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;

    public static Result<Customer> Create(CustomerId id, string name, string email, string phone)
    {
        name = name.Trim();
        email = email.Trim();
        phone = phone.Trim();

        if (name.Length is 0 or > 120)
            return Result<Customer>.Failure(Error.Validation("Введите имя покупателя длиной до 120 символов."));
        if (email.Length > 254 || !MailAddress.TryCreate(email, out var address) || address.Address != email)
            return Result<Customer>.Failure(Error.Validation("Введите действительный адрес электронной почты."));
        if (phone.Length > 40)
            return Result<Customer>.Failure(Error.Validation("Номер телефона должен быть не длиннее 40 символов."));

        return Result<Customer>.Success(new Customer(id) { Name = name, Email = email, Phone = phone });
    }
}
