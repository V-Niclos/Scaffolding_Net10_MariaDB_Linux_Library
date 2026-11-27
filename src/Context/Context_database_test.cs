using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microting.EntityFrameworkCore.MySql.Scaffolding.Internal;
using Your_SpaceName.Data.Your_database_test.Entities;

namespace Your_SpaceName.Data.Your_database_test.Context;

public partial class Context_database_test : DbContext
{
    public Context_database_test()
    {
    }

    public Context_database_test(DbContextOptions<Context_database_test> options)
        : base(options)
    {
    }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TodoItem> TodoItems { get; set; }

    public virtual DbSet<TodoStatus> TodoStatuses { get; set; }

    public virtual DbSet<User> Users { get; set; }
    // TODO REMOVE THIS CONNECTIONG STRING, 
    /*
    
 protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=Your_database_test;user=Your_user;password=Your_password", Microsoft.EntityFrameworkCore.ServerVersion.Parse("11.8.6-mariadb"));
    */
   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
        });

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("current_timestamp(6)");
            entity.Property(e => e.UpdatedAtUtc)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp(6)");

            entity.HasOne(d => d.OwnerUser).WithMany(p => p.TodoItems)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TodoItems_Users");

            entity.HasOne(d => d.Status).WithMany(p => p.TodoItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TodoItems_TodoStatuses");
        });

        modelBuilder.Entity<TodoStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.Property(e => e.CreatedAtUtc).HasDefaultValueSql("current_timestamp(6)");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_UserRoles_Roles"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK_UserRoles_Users"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("UserRoles");
                        j.HasIndex(new[] { "RoleId" }, "FK_UserRoles_Roles");
                        j.IndexerProperty<int>("UserId").HasColumnType("int(11)");
                        j.IndexerProperty<int>("RoleId").HasColumnType("int(11)");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
