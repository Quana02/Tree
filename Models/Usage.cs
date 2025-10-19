using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Usage
{
    public int Usageid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantusage> Plantusages { get; set; } = new List<Plantusage>();
}
