using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantdetail
{
    public int Detailid { get; set; }

    public int? Plantid { get; set; }

    public string? Watering { get; set; }

    public virtual Plant? Plant { get; set; }
}
