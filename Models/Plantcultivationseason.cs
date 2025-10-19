using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantcultivationseason
{
    public int Cultivationid { get; set; }

    public int? Plantid { get; set; }

    public int? Seasonid { get; set; }

    public virtual Plant? Plant { get; set; }

    public virtual Season? Season { get; set; }
}
