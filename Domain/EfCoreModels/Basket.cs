using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Basket
{
    public int BasketId { get; set; }

    public bool? SelectProduct { get; set; }

    public int? CountProduct { get; set; }

    public int? AccId { get; set; }

    public int? ProductId { get; set; }

    public virtual Account? Acc { get; set; }

    public virtual Product? Product { get; set; }
}
