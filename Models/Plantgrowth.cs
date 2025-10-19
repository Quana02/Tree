using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantgrowth
{
    public int Plantgrowthid { get; set; }

    public int? Plantid { get; set; }

    public int? Growthcharacteristicid { get; set; }

    public virtual Growthcharacteristic? Growthcharacteristic { get; set; }

    public virtual Plant? Plant { get; set; }
}
