using Microsoft.EntityFrameworkCore;
using Condominio.Web.Models;

namespace Condominio.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }
        public DbSet<Apartamento> Apartamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<Permission>().ToTable("Permissions");
            modelBuilder.Entity<AppUser>().ToTable("Users");
            modelBuilder.Entity<Menu>().ToTable("Menus");
            modelBuilder.Entity<AuditLog>().ToTable("AuditLogs");
            modelBuilder.Entity<OtpCode>().ToTable("OtpCodes");
            modelBuilder.Entity<Apartamento>().ToTable("Apartamentos");

            base.OnModelCreating(modelBuilder);

            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
                {
                    relationship.DeleteBehavior = DeleteBehavior.Restrict;
                }

            // Configurar relaciones
            modelBuilder.Entity<OtpCode>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AppUser>()
                .HasOne(u => u.Apartamento)
                .WithMany()
                .HasForeignKey(u => u.ApartamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice único para evitar duplicados de GoogleId
            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.GoogleId)
                .IsUnique()
                .HasFilter("[GoogleId] IS NOT NULL");

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    RoleId = 1,
                    RoleName = "Admin",
                    IsActive = true,
                    InsUser = "system",
                    InsDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdUser = null,
                    UpdDate = null
                },
                new Role
                {
                    RoleId = 2,
                    RoleName = "Vecino",
                    IsActive = true,
                    InsUser = "system",
                    InsDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdUser = null,
                    UpdDate = null
                }
            );

            modelBuilder.Entity<Apartamento>().HasData(
                new Apartamento
                {
                    ApartamentoId = 1,
                    Codigo = "A-101",
                    CondominioId = 1,
                    IsActive = true,
                    InsUser = "system",
                    InsDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdUser = null,
                    UpdDate = null
                }
            );

            modelBuilder.Entity<AppUser>().HasData(
                new AppUser
                {
                    UserId = 1,
                    UserName = "rcardenas72",
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@domain.com",
                    RoleId = 1,
                    IsAdmin = true,
                    IsActive = true,
                    ApartamentoId = 1,
                    MustChangePin = true,
                    Telefono = "04121234567",
                    PropietarioTipo = "Propietario",
                    InsUser = "system",
                    InsDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    UpdUser = null,
                    UpdDate = null,
                    Role = null!,
                    Apartamento = null!
                }
            );
        }
    }
}
