using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Product
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? ProductDescription { get; set; }

    public decimal? MainPrice { get; set; }

    public decimal? DisplayPrice { get; set; }

    public int? DiscountPercentage { get; set; }

    public int? Stock { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public int? Createdby { get; set; }

    public bool? Issale { get; set; }

    public virtual ICollection<Basket> Baskets { get; set; } = new List<Basket>();

    public virtual Brand? Brand { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Admin? CreatedbyNavigation { get; set; }

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual ICollection<SmartSearch> SmartSearches { get; set; } = new List<SmartSearch>();
}
