using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantfertilizer
{
    public int Plantfertilizerid { get; set; }

    public int? Plantid { get; set; }

    public int? Fertilizerid { get; set; }

    public string? Usage { get; set; }

    public virtual Fertilizer? Fertilizer { get; set; }

    public virtual Plant? Plant { get; set; }
}
