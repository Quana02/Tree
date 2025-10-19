using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Fertilizer
{
    public int Fertilizerid { get; set; }

    public string Name { get; set; } = null!;

    public string? Type { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Plantfertilizer> Plantfertilizers { get; set; } = new List<Plantfertilizer>();
}
