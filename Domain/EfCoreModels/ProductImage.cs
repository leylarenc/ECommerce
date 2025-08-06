using System;
using System.Collections.Generic;

namespace Domain.EfCoreModels;

public partial class ProductImage
{
    public int ImgId { get; set; }

    public byte[]? Images { get; set; }

    public int? ProductId { get; set; }

    public string? FileName { get; set; }

    public virtual Product? Product { get; set; }
}
