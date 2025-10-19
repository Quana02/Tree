using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Pest
{
    public int Pestid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantpest> Plantpests { get; set; } = new List<Plantpest>();

    public virtual ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
}
