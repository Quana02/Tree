using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plantsoil
{
    public int Plantsoilid { get; set; }

    public int? Plantid { get; set; }

    public int? Soiltypeid { get; set; }

    public virtual Plant? Plant { get; set; }

    public virtual Soiltype? Soiltype { get; set; }
}
