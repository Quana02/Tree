using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Disease
{
    public int Diseaseid { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Plantdisease> Plantdiseases { get; set; } = new List<Plantdisease>();

    public virtual ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
}
