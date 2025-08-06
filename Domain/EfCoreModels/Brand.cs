using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Brand
{
    public int BrandId { get; set; }

    public string? BrandName { get; set; }

    public byte[]? BrandLogo { get; set; }

    public string? FileName { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<SmartSearch> SmartSearches { get; set; } = new List<SmartSearch>();
}
