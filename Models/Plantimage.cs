using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantimage
{
    public int Imageid { get; set; }

    public int? Plantid { get; set; }

    public string Imageurl { get; set; } = null!;

    public virtual Plant? Plant { get; set; }
}
