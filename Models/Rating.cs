using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Rating
{
    public int Ratingid { get; set; }
    public int Userid { get; set; }
    public int Plantid { get; set; }
    public int Ratingvalue { get; set; }
    public DateTime Createdat { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual Plant Plant { get; set; } = null!;
}