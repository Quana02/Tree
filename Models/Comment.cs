using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Comment
{
    public int Commentid { get; set; }
    public int Userid { get; set; }
    public int Plantid { get; set; }
    public string Content { get; set; } = null!;
    public DateTime Createdat { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual Plant Plant { get; set; } = null!;
}