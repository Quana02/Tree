using System;
using System.Collections.Generic;

namespace Tree.Models;

public partial class Plant
{
    public int Plantid { get; set; }

    public int? Categoryid { get; set; }

    public string Commonname { get; set; } = null!;

    public string Scientificname { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? Createdat { get; set; }

    public DateTime? Updatedat { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Plantclimate> Plantclimates { get; set; } = new List<Plantclimate>();

    public virtual ICollection<Plantcultivationseason> Plantcultivationseasons { get; set; } = new List<Plantcultivationseason>();

    public virtual ICollection<Plantdetail> Plantdetails { get; set; } = new List<Plantdetail>();

    public virtual ICollection<Plantdisease> Plantdiseases { get; set; } = new List<Plantdisease>();

    public virtual ICollection<Plantfertilizer> Plantfertilizers { get; set; } = new List<Plantfertilizer>();

    public virtual ICollection<Plantgrowth> Plantgrowths { get; set; } = new List<Plantgrowth>();

    public virtual ICollection<Plantharvestseason> Plantharvestseasons { get; set; } = new List<Plantharvestseason>();

    public virtual ICollection<Plantimage> Plantimages { get; set; } = new List<Plantimage>();

    public virtual ICollection<Plantpest> Plantpests { get; set; } = new List<Plantpest>();

    public virtual ICollection<Plantsoil> Plantsoils { get; set; } = new List<Plantsoil>();

    public virtual ICollection<Plantusage> Plantusages { get; set; } = new List<Plantusage>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
