using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantusage
{
    public int Plantusageid { get; set; }

    public int? Plantid { get; set; }

    public int? Usageid { get; set; }

    public virtual Plant? Plant { get; set; }

    public virtual Usage? Usage { get; set; }
}
