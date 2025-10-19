using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Climate
{
    public int Climateid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantclimate> Plantclimates { get; set; } = new List<Plantclimate>();
}
