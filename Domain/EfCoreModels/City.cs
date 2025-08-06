using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class City
{
    public int CityId { get; set; }

    public string? CityName { get; set; }

    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    public virtual ICollection<Town> Towns { get; set; } = new List<Town>();
}
