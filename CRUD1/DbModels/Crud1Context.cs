using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CRUD1.DbModels;

public partial class Crud1Context : DbContext
{
    public Crud1Context()
    {
    }

    public Crud1Context(DbContextOptions<Crud1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<SysLogin> SysLogins { get; set; }

    public virtual DbSet<SysUser> SysUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-VI4JSGHT; Initial Catalog=CRUD1;Integrated Security=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SysLogin>(entity =>
        {
            entity.HasKey(e => e.SysLoginId).HasName("PK__Sys_Logi__117DF82E2137D326");

            entity.ToTable("Sys_Login");

            entity.Property(e => e.SysLoginId)
                .ValueGeneratedNever()
                .HasColumnName("Sys_LoginId");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HashPassword).HasMaxLength(500);
            entity.Property(e => e.SysId).HasColumnName("Sys_Id");
            entity.Property(e => e.UserId).HasMaxLength(50);

            entity.HasOne(d => d.Sys).WithMany(p => p.SysLogins)
                .HasForeignKey(d => d.SysId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Sys_Login__Sys_I__3B75D760");
        });

        modelBuilder.Entity<SysUser>(entity =>
        {
            entity.HasKey(e => e.SysId).HasName("PK__Sys_User__E19F35319D4AAA9C");

            entity.ToTable("Sys_User");

            entity.Property(e => e.SysId)
                .ValueGeneratedNever()
                .HasColumnName("Sys_Id");
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(200);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.Hobbies).HasMaxLength(20);
            entity.Property(e => e.Mobile).HasMaxLength(50);
            entity.Property(e => e.PhotoUrl)
                .HasMaxLength(500)
                .HasColumnName("PhotoURL");
            entity.Property(e => e.UserId).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
