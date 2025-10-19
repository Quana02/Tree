using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class User
{
    public int Userid { get; set; }

    public string Fullname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Passwordhash { get; set; } = null!;

    public string? Role { get; set; }

    public DateTime? Createdat { get; set; }

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
