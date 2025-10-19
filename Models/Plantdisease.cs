using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantdisease
{
    public int Plantdiseaseid { get; set; }

    public int? Plantid { get; set; }

    public int? Diseaseid { get; set; }

    public virtual Disease? Disease { get; set; }

    public virtual Plant? Plant { get; set; }
}
