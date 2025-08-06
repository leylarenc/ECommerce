using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Address
{
    public int AddressId { get; set; }

    public string? AddressName { get; set; }

    public string? AddressDescription { get; set; }

    public int? CityId { get; set; }

    public int? TownId { get; set; }

    public int? AccId { get; set; }

    public virtual Account? Acc { get; set; }

    public virtual City? City { get; set; }

    public virtual Town? Town { get; set; }
}
