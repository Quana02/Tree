using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantclimate
{
    public int Plantclimateid { get; set; }

    public int? Plantid { get; set; }

    public int? Climateid { get; set; }

    public virtual Climate? Climate { get; set; }

    public virtual Plant? Plant { get; set; }
}
