using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class Category
{
    public int CategoryId { get; set; }

    public int? ParentCategory { get; set; }

    public string? CategoryName { get; set; }

    public int? Degree { get; set; }

    public virtual ICollection<Category> InverseParentCategoryNavigation { get; set; } = new List<Category>();

    public virtual Category? ParentCategoryNavigation { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<SmartSearch> SmartSearches { get; set; } = new List<SmartSearch>();
}
