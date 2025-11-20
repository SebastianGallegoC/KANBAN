/**
 * ApplicationDbContext.cs
 * Contexto de Entity Framework Core para la base de datos
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace KanbanSystem.Infrastructure.Data;

/// <summary>
/// Contexto de base de datos principal de la aplicación
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Constructor del contexto
    /// </summary>
    /// <param name="options">Opciones de configuración del contexto</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Conjunto de usuarios
    /// </summary>
    public DbSet<User> Users { get; set; }

    /// <summary>
    /// Conjunto de roles
    /// </summary>
    public DbSet<Role> Roles { get; set; }

    /// <summary>
    /// Conjunto de tareas
    /// </summary>
    public DbSet<TaskItem> Tasks { get; set; }

    /// <summary>
    /// Conjunto de proyectos
    /// </summary>
    public DbSet<Project> Projects { get; set; }

    /// <summary>
    /// Conjunto de logs de auditoría
    /// </summary>
    public DbSet<AuditLog> AuditLogs { get; set; }

    /// <summary>
    /// Configuración del modelo de la base de datos
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PasswordSalt).IsRequired();
            
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de la entidad Role
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Configuración de la entidad TaskItem
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.Priority).IsRequired();

            entity.HasOne(e => e.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AssignedToUser)
                .WithMany(u => u.Tasks)
                .HasForeignKey(e => e.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Order);
        });

        // Configuración de la entidad Project
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);

            entity.HasOne(e => e.CreatedByUser)
                .WithMany(u => u.CreatedProjects)
                .HasForeignKey(e => e.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de la entidad AuditLog
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
            entity.Property(e => e.EntityName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.IpAddress).HasMaxLength(45);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.CreatedAt);
        });

        // Datos semilla (Seed Data)
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Datos iniciales para la base de datos
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo</param>
    private void SeedData(ModelBuilder modelBuilder)
    {
        // Roles iniciales
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin", Description = "Administrador del sistema con acceso completo", CreatedAt = DateTime.UtcNow },
            new Role { Id = 2, Name = "User", Description = "Usuario estándar con permisos limitados", CreatedAt = DateTime.UtcNow },
            new Role { Id = 3, Name = "Teacher", Description = "Profesor con permisos para gestionar proyectos", CreatedAt = DateTime.UtcNow }
        );

        // Usuario administrador por defecto
        // Password: Admin123! (debe ser cambiado en producción)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "Administrador del Sistema",
                Email = "admin@kanban.com",
                Username = "admin",
                PasswordHash = "AQAAAAEAACcQAAAAEJ1+sD9K8mZZ8fZ0qZ8vZ0qZ8vZ0qZ8vZ0qZ8vZ0qZ8vZ0qZ8vZ0qZ8vZ0qZ8vZ0qZ==", // Placeholder - será reemplazado
                PasswordSalt = "RandomSaltValue123", // Placeholder - será reemplazado
                RoleId = 1,
                CreatedAt = DateTime.UtcNow
            }
        );
    }

    /// <summary>
    /// Sobrescribe SaveChanges para actualizar automáticamente fechas
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
