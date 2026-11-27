using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BeautyCoreDAL.Models;

public partial class EDocContext : DbContext
{
    public EDocContext()
    {
    }

    public EDocContext(DbContextOptions<EDocContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppFormFieldNameMapping> AppFormFieldNameMappings { get; set; }

    public virtual DbSet<ElecDoc> ElecDocs { get; set; }

    public virtual DbSet<FormDoc> FormDocs { get; set; }

    public virtual DbSet<MedEdu> MedEdus { get; set; }

    public virtual DbSet<MedEduForm> MedEduForms { get; set; }

    public virtual DbSet<TreatDocLink> TreatDocLinks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:edocConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Chinese_Taiwan_Stroke_CI_AS");

        modelBuilder.Entity<AppFormFieldNameMapping>(entity =>
        {
            entity.HasKey(e => e.AppFieldName);

            entity.ToTable("AppFormFieldNameMapping");

            entity.Property(e => e.AppFieldName).HasMaxLength(50);
            entity.Property(e => e.FormFieldName).HasMaxLength(50);
        });

        modelBuilder.Entity<ElecDoc>(entity =>
        {
            entity.HasKey(e => e.Pkey).HasName("PK_ElecDocs");

            entity.ToTable("ElecDoc");

            entity.Property(e => e.Pkey)
                .HasComment("Unique key for uploaded file.")
                .HasColumnName("PKey");
            entity.Property(e => e.Data).HasComment("The data from the uploaded file.");
            entity.Property(e => e.DateUpdate)
                .HasComment("Date the record was last modified.")
                .HasColumnType("datetime");
            entity.Property(e => e.FileDescription)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasComment("Optional description of the uploaded file.");
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("Type of file (environmental data upload etc.)");
            entity.Property(e => e.FormNum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.UserUpdate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("User login to last modify this record.");
        });

        modelBuilder.Entity<FormDoc>(entity =>
        {
            entity.HasKey(e => e.Pkey).HasName("PK_Forms");

            entity.Property(e => e.Pkey).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FormName).HasMaxLength(50);
            entity.Property(e => e.FormNum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FormType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MedEdu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MedEdu_1");

            entity.ToTable("MedEdu");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUser).HasMaxLength(50);
            entity.Property(e => e.CustId)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CustName).HasMaxLength(20);
            entity.Property(e => e.DocId).HasMaxLength(30);
            entity.Property(e => e.DocId2).HasMaxLength(30);
            entity.Property(e => e.DocName).HasMaxLength(30);
            entity.Property(e => e.DocName2).HasMaxLength(30);
            entity.Property(e => e.HealDetailNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_detail_no");
            entity.Property(e => e.ItemName).HasMaxLength(200);
        });

        modelBuilder.Entity<MedEduForm>(entity =>
        {
            entity.ToTable("MedEdu_Forms");

            entity.Property(e => e.FormName).HasMaxLength(50);
            entity.Property(e => e.FormNum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FormType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReadTime).HasColumnType("datetime");
            entity.Property(e => e.UrlAddress)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TreatDocLink>(entity =>
        {
            entity.HasKey(e => e.Pkey).HasName("PK_TreatDoc");

            entity.ToTable("TreatDocLink");

            entity.Property(e => e.Pkey).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FormName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FormNum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FormType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.HealDetailNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("heal_detail_no");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
