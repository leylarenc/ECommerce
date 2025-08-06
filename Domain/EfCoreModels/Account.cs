using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Account
{
    public int AccId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNo { get; set; }

    public byte[]? PasswordHash { get; set; }

    public byte[]? PasswordSalt { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual ICollection<Basket> Baskets { get; set; } = new List<Basket>();
}
