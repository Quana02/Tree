using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Growthcharacteristic
{
    public int Growthcharacteristicid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantgrowth> Plantgrowths { get; set; } = new List<Plantgrowth>();
}
