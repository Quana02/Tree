using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Season
{
    public int Seasonid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantcultivationseason> Plantcultivationseasons { get; set; } = new List<Plantcultivationseason>();

    public virtual ICollection<Plantharvestseason> Plantharvestseasons { get; set; } = new List<Plantharvestseason>();
}
