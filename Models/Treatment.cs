using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Treatment
{
    public int Treatmentid { get; set; }

    public string Description { get; set; } = null!;

    public virtual ICollection<Disease> Diseases { get; set; } = new List<Disease>();

    public virtual ICollection<Pest> Pests { get; set; } = new List<Pest>();
}
