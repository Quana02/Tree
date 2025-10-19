using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Tree.Models;

public partial class TreeContext : DbContext
{
    public TreeContext()
    {
    }

    public TreeContext(DbContextOptions<TreeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Climate> Climates { get; set; }

    public virtual DbSet<Disease> Diseases { get; set; }

    public virtual DbSet<Fertilizer> Fertilizers { get; set; }

    public virtual DbSet<Growthcharacteristic> Growthcharacteristics { get; set; }

    public virtual DbSet<Pest> Pests { get; set; }

    public virtual DbSet<Plant> Plants { get; set; }

    public virtual DbSet<Plantclimate> Plantclimates { get; set; }

    public virtual DbSet<Plantcultivationseason> Plantcultivationseasons { get; set; }

    public virtual DbSet<Plantdetail> Plantdetails { get; set; }

    public virtual DbSet<Plantdisease> Plantdiseases { get; set; }

    public virtual DbSet<Plantfertilizer> Plantfertilizers { get; set; }

    public virtual DbSet<Plantgrowth> Plantgrowths { get; set; }

    public virtual DbSet<Plantharvestseason> Plantharvestseasons { get; set; }

    public virtual DbSet<Plantimage> Plantimages { get; set; }

    public virtual DbSet<Plantpest> Plantpests { get; set; }

    public virtual DbSet<Plantsoil> Plantsoils { get; set; }

    public virtual DbSet<Plantusage> Plantusages { get; set; }

    public virtual DbSet<Season> Seasons { get; set; }

    public virtual DbSet<Soiltype> Soiltypes { get; set; }

    public virtual DbSet<Treatment> Treatments { get; set; }

    public virtual DbSet<Usage> Usages { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Để trống hoặc dùng cấu hình từ DI
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Categoryid).HasName("categories_pkey");

            entity.ToTable("categories");

            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Climate>(entity =>
        {
            entity.HasKey(e => e.Climateid).HasName("climates_pkey");

            entity.ToTable("climates");

            entity.Property(e => e.Climateid).HasColumnName("climateid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Disease>(entity =>
        {
            entity.HasKey(e => e.Diseaseid).HasName("diseases_pkey");

            entity.ToTable("diseases");

            entity.Property(e => e.Diseaseid).HasColumnName("diseaseid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.HasMany(d => d.Treatments).WithMany(p => p.Diseases)
                .UsingEntity<Dictionary<string, object>>(
                    "Diseasetreatment",
                    r => r.HasOne<Treatment>().WithMany()
                        .HasForeignKey("Treatmentid")
                        .HasConstraintName("diseasetreatments_treatmentid_fkey"),
                    l => l.HasOne<Disease>().WithMany()
                        .HasForeignKey("Diseaseid")
                        .HasConstraintName("diseasetreatments_diseaseid_fkey"),
                    j =>
                    {
                        j.HasKey("Diseaseid", "Treatmentid").HasName("diseasetreatments_pkey");
                        j.ToTable("diseasetreatments");
                        j.IndexerProperty<int>("Diseaseid").HasColumnName("diseaseid");
                        j.IndexerProperty<int>("Treatmentid").HasColumnName("treatmentid");
                    });
        });

        modelBuilder.Entity<Fertilizer>(entity =>
        {
            entity.HasKey(e => e.Fertilizerid).HasName("fertilizers_pkey");

            entity.ToTable("fertilizers");

            entity.Property(e => e.Fertilizerid).HasColumnName("fertilizerid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Type)
                .HasMaxLength(100)
                .HasColumnName("type");
        });

        modelBuilder.Entity<Growthcharacteristic>(entity =>
        {
            entity.HasKey(e => e.Growthcharacteristicid).HasName("growthcharacteristics_pkey");

            entity.ToTable("growthcharacteristics");

            entity.Property(e => e.Growthcharacteristicid).HasColumnName("growthcharacteristicid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Pest>(entity =>
        {
            entity.HasKey(e => e.Pestid).HasName("pests_pkey");

            entity.ToTable("pests");

            entity.Property(e => e.Pestid).HasColumnName("pestid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.HasMany(d => d.Treatments).WithMany(p => p.Pests)
                .UsingEntity<Dictionary<string, object>>(
                    "Pesttreatment",
                    r => r.HasOne<Treatment>().WithMany()
                        .HasForeignKey("Treatmentid")
                        .HasConstraintName("pesttreatments_treatmentid_fkey"),
                    l => l.HasOne<Pest>().WithMany()
                        .HasForeignKey("Pestid")
                        .HasConstraintName("pesttreatments_pestid_fkey"),
                    j =>
                    {
                        j.HasKey("Pestid", "Treatmentid").HasName("pesttreatments_pkey");
                        j.ToTable("pesttreatments");
                        j.IndexerProperty<int>("Pestid").HasColumnName("pestid");
                        j.IndexerProperty<int>("Treatmentid").HasColumnName("treatmentid");
                    });
        });

        modelBuilder.Entity<Plant>(entity =>
        {
            entity.HasKey(e => e.Plantid).HasName("plants_pkey");

            entity.ToTable("plants");

            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Commonname)
                .HasMaxLength(255)
                .HasColumnName("commonname");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Scientificname)
                .HasMaxLength(255)
                .HasColumnName("scientificname");
            entity.Property(e => e.Updatedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updatedat");

            entity.HasOne(d => d.Category).WithMany(p => p.Plants)
                .HasForeignKey(d => d.Categoryid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("plants_categoryid_fkey");
        });

        modelBuilder.Entity<Plantclimate>(entity =>
        {
            entity.HasKey(e => e.Plantclimateid).HasName("plantclimates_pkey");

            entity.ToTable("plantclimates");

            entity.HasIndex(e => new { e.Plantid, e.Climateid }, "uq_plant_climate").IsUnique();

            entity.Property(e => e.Plantclimateid).HasColumnName("plantclimateid");
            entity.Property(e => e.Climateid).HasColumnName("climateid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");

            entity.HasOne(d => d.Climate).WithMany(p => p.Plantclimates)
                .HasForeignKey(d => d.Climateid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantclimates_climateid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantclimates)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantclimates_plantid_fkey");
        });

        modelBuilder.Entity<Plantcultivationseason>(entity =>
        {
            entity.HasKey(e => e.Cultivationid).HasName("plantcultivationseasons_pkey");

            entity.ToTable("plantcultivationseasons");

            entity.HasIndex(e => new { e.Plantid, e.Seasonid }, "plantcultivationseasons_plantid_seasonid_key").IsUnique();

            entity.Property(e => e.Cultivationid).HasColumnName("cultivationid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Seasonid).HasColumnName("seasonid");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantcultivationseasons)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantcultivationseasons_plantid_fkey");

            entity.HasOne(d => d.Season).WithMany(p => p.Plantcultivationseasons)
                .HasForeignKey(d => d.Seasonid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantcultivationseasons_seasonid_fkey");
        });

        modelBuilder.Entity<Plantdetail>(entity =>
        {
            entity.HasKey(e => e.Detailid).HasName("plantdetails_pkey");

            entity.ToTable("plantdetails");

            entity.Property(e => e.Detailid).HasColumnName("detailid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Watering).HasColumnName("watering");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantdetails)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantdetails_plantid_fkey");
        });

        modelBuilder.Entity<Plantdisease>(entity =>
        {
            entity.HasKey(e => e.Plantdiseaseid).HasName("plantdiseases_pkey");

            entity.ToTable("plantdiseases");

            entity.HasIndex(e => new { e.Plantid, e.Diseaseid }, "uq_plant_disease").IsUnique();

            entity.Property(e => e.Plantdiseaseid).HasColumnName("plantdiseaseid");
            entity.Property(e => e.Diseaseid).HasColumnName("diseaseid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");

            entity.HasOne(d => d.Disease).WithMany(p => p.Plantdiseases)
                .HasForeignKey(d => d.Diseaseid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantdiseases_diseaseid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantdiseases)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantdiseases_plantid_fkey");
        });

        modelBuilder.Entity<Plantfertilizer>(entity =>
        {
            entity.HasKey(e => e.Plantfertilizerid).HasName("plantfertilizers_pkey");

            entity.ToTable("plantfertilizers");

            entity.HasIndex(e => new { e.Plantid, e.Fertilizerid }, "uq_plant_fertilizer").IsUnique();

            entity.Property(e => e.Plantfertilizerid).HasColumnName("plantfertilizerid");
            entity.Property(e => e.Fertilizerid).HasColumnName("fertilizerid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Usage).HasColumnName("usage");

            entity.HasOne(d => d.Fertilizer).WithMany(p => p.Plantfertilizers)
                .HasForeignKey(d => d.Fertilizerid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantfertilizers_fertilizerid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantfertilizers)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantfertilizers_plantid_fkey");
        });

        modelBuilder.Entity<Plantgrowth>(entity =>
        {
            entity.HasKey(e => e.Plantgrowthid).HasName("plantgrowth_pkey");

            entity.ToTable("plantgrowth");

            entity.HasIndex(e => new { e.Plantid, e.Growthcharacteristicid }, "uq_plant_growth").IsUnique();

            entity.Property(e => e.Plantgrowthid).HasColumnName("plantgrowthid");
            entity.Property(e => e.Growthcharacteristicid).HasColumnName("growthcharacteristicid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");

            entity.HasOne(d => d.Growthcharacteristic).WithMany(p => p.Plantgrowths)
                .HasForeignKey(d => d.Growthcharacteristicid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantgrowth_growthcharacteristicid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantgrowths)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantgrowth_plantid_fkey");
        });

        modelBuilder.Entity<Plantharvestseason>(entity =>
        {
            entity.HasKey(e => e.Harvestid).HasName("plantharvestseasons_pkey");

            entity.ToTable("plantharvestseasons");

            entity.HasIndex(e => new { e.Plantid, e.Seasonid }, "plantharvestseasons_plantid_seasonid_key").IsUnique();

            entity.Property(e => e.Harvestid).HasColumnName("harvestid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Seasonid).HasColumnName("seasonid");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantharvestseasons)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantharvestseasons_plantid_fkey");

            entity.HasOne(d => d.Season).WithMany(p => p.Plantharvestseasons)
                .HasForeignKey(d => d.Seasonid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantharvestseasons_seasonid_fkey");
        });

        modelBuilder.Entity<Plantimage>(entity =>
        {
            entity.HasKey(e => e.Imageid).HasName("plantimages_pkey");

            entity.ToTable("plantimages");

            entity.Property(e => e.Imageid).HasColumnName("imageid");
            entity.Property(e => e.Imageurl).HasColumnName("imageurl");
            entity.Property(e => e.Plantid).HasColumnName("plantid");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantimages)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantimages_plantid_fkey");
        });

        modelBuilder.Entity<Plantpest>(entity =>
        {
            entity.HasKey(e => e.Plantpestid).HasName("plantpests_pkey");

            entity.ToTable("plantpests");

            entity.HasIndex(e => new { e.Plantid, e.Pestid }, "uq_plant_pest").IsUnique();

            entity.Property(e => e.Plantpestid).HasColumnName("plantpestid");
            entity.Property(e => e.Pestid).HasColumnName("pestid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");

            entity.HasOne(d => d.Pest).WithMany(p => p.Plantpests)
                .HasForeignKey(d => d.Pestid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantpests_pestid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantpests)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantpests_plantid_fkey");
        });

        modelBuilder.Entity<Plantsoil>(entity =>
        {
            entity.HasKey(e => e.Plantsoilid).HasName("plantsoils_pkey");

            entity.ToTable("plantsoils");

            entity.HasIndex(e => new { e.Plantid, e.Soiltypeid }, "uq_plant_soil").IsUnique();

            entity.Property(e => e.Plantsoilid).HasColumnName("plantsoilid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Soiltypeid).HasColumnName("soiltypeid");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantsoils)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantsoils_plantid_fkey");

            entity.HasOne(d => d.Soiltype).WithMany(p => p.Plantsoils)
                .HasForeignKey(d => d.Soiltypeid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantsoils_soiltypeid_fkey");
        });

        modelBuilder.Entity<Plantusage>(entity =>
        {
            entity.HasKey(e => e.Plantusageid).HasName("plantusages_pkey");

            entity.ToTable("plantusages");

            entity.HasIndex(e => new { e.Plantid, e.Usageid }, "uq_plant_usage").IsUnique();

            entity.Property(e => e.Plantusageid).HasColumnName("plantusageid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Usageid).HasColumnName("usageid");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantusages)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantusages_plantid_fkey");

            entity.HasOne(d => d.Usage).WithMany(p => p.Plantusages)
                .HasForeignKey(d => d.Usageid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantusages_usageid_fkey");
        });

        modelBuilder.Entity<Season>(entity =>
        {
            entity.HasKey(e => e.Seasonid).HasName("seasons_pkey");

            entity.ToTable("seasons");

            entity.Property(e => e.Seasonid).HasColumnName("seasonid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Soiltype>(entity =>
        {
            entity.HasKey(e => e.Soiltypeid).HasName("soiltypes_pkey");

            entity.ToTable("soiltypes");

            entity.Property(e => e.Soiltypeid).HasColumnName("soiltypeid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Treatment>(entity =>
        {
            entity.HasKey(e => e.Treatmentid).HasName("treatments_pkey");

            entity.ToTable("treatments");

            entity.Property(e => e.Treatmentid).HasColumnName("treatmentid");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<Usage>(entity =>
        {
            entity.HasKey(e => e.Usageid).HasName("usages_pkey");

            entity.ToTable("usages");

            entity.Property(e => e.Usageid).HasColumnName("usageid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(255)
                .HasColumnName("fullname");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(255)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValueSql("'enduser'::character varying")
                .HasColumnName("role");
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasKey(e => e.Ratingid).HasName("ratings_pkey");
            entity.ToTable("ratings");
            entity.Property(e => e.Ratingid).HasColumnName("ratingid");
            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Ratingvalue).HasColumnName("ratingvalue");
            entity.Property(e => e.Createdat).HasColumnName("createdat");

            entity.HasOne(d => d.User).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ratings_userid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("ratings_plantid_fkey");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Commentid).HasName("comments_pkey");
            entity.ToTable("comments");
            entity.Property(e => e.Commentid).HasColumnName("commentid");
            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.Createdat).HasColumnName("createdat");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("comments_userid_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.Comments)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("comments_plantid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
