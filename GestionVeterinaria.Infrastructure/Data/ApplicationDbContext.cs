
using Microsoft.EntityFrameworkCore;
using GestionVeterinaria.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GestionVeterinaria.Domain;

namespace GestionVeterinaria.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Aquí registras tu tabla Persona
        public DbSet<Persona> Personas { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;

        public DbSet<Mascota> Mascotas { get; set; } = null!;

        public DbSet<CitaVeterinaria> CitaVeterinarias { get; set; } = null!;

        public DbSet<Medicamento> Medicamentos { get; set; }

        public DbSet<CitaVeterinaria> Citas { get; set; }



        // Agrega esto debajo de tus DbSet
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración para la tabla Persona (Siguiendo el estilo del video)
            modelBuilder.Entity<Persona>(entity =>
            {
                entity.ToTable("Persona"); // Nombre de la tabla en la base de datos
                entity.HasKey(e => e.Id);  // Llave primaria

                entity.Property(e => e.Nombre)
                    .IsRequired()           // Campo obligatorio
                    .HasMaxLength(100);     // Límite de caracteres

                entity.Property(e => e.Direccion)
                    .IsRequired()
                    .HasMaxLength(250);

                // Aquí configuramos la relación con Categoría
                entity.HasOne(d => d.Categoria)
                    .WithMany()
                    .HasForeignKey(d => d.CategoriaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración para la tabla Categoria
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.ToTable("Categoria");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(50);
            });


            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.NombreCompleto)
                    .IsRequired()
                    .HasMaxLength(75);
            });


            modelBuilder.Entity<Mascota>(entity =>
            {


                entity.HasKey(e => e.Id);

               
                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Especie)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(e => e.Raza)
                    .IsRequired()
                    .HasMaxLength(30);

                // RELACIÓN: Una Persona tiene muchas Mascotas (Dueño_Id)
                entity.HasOne(e => e.Persona)
                    .WithMany() 
                    .HasForeignKey(e => e.PersonaId)
                    .OnDelete(DeleteBehavior.Cascade); // Si borras al dueño, se borran sus mascotas

            });

            modelBuilder.Entity<CitaVeterinaria>(entity =>
            {

                // Esta línea le dice a C# que busque la tabla con "S" en Postgres
                entity.ToTable("CitaVeterinarias");


                entity.HasKey(e => e.Id);

                // Configuración para IdVeter (Veterinario)
                entity.HasOne(e => e.Veterinario)
                    .WithMany()
                    .HasForeignKey(e => e.IdVeter) // Nombre exacto de tu pizarra
                    .OnDelete(DeleteBehavior.Restrict);

                // Configuración para MascotaId
                entity.HasOne(e => e.Mascota)
                    .WithMany()
                    .HasForeignKey(e => e.MascotaId) // Nombre exacto de tu pizarra
                    .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<CitaVeterinaria>(entity =>
            {
                entity.HasOne(c => c.Medicamento)
                  .WithMany(m => m.Citas)
                  .HasForeignKey(c => c.MedicamentoId)
                  .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<Medicamento>(entity => {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
            });


        }

        




    }
}
