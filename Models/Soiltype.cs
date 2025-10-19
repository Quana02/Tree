using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Soiltype
{
    public int Soiltypeid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantsoil> Plantsoils { get; set; } = new List<Plantsoil>();
}
