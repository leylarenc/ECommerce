using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class SmartSearch
{
    public int SmrtSearchId { get; set; }

    public string? SearchText { get; set; }

    public int? ProductId { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Product? Product { get; set; }
}
