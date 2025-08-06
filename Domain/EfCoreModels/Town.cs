using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Town
{
    public int TownId { get; set; }

    public string? TownName { get; set; }

    public int? CityId { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual City? City { get; set; }
}
