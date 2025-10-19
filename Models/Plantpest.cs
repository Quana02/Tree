using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantpest
{
    public int Plantpestid { get; set; }

    public int? Plantid { get; set; }

    public int? Pestid { get; set; }

    public virtual Pest? Pest { get; set; }

    public virtual Plant? Plant { get; set; }
}
