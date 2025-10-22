using Microsoft.EntityFrameworkCore;
using SkyTravelConsole.Models;

namespace SkyTravelConsole.Data;

public class AppDbContext : DbContext
{
    public DbSet<Vuelos> Vuelo => Set<Vuelos>();
    public DbSet<Pasajeros> Pasajero => Set<Pasajeros>();
    public DbSet<Reservas> Reserva => Set<Reservas>();
    public DbSet<HistorialTickets> HistorialTicket => Set<HistorialTickets>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseMySql(
            "server=localhost;database=SkyTravelDB;user=skyuser;password=SkyPasword123!",
            ServerVersion.AutoDetect("server=localhost;database=SkyTravelDB;user=skyuser;password=SkyPasword123!"));

    protected override void OnModelCreating(ModelBuilder b)
    {
        // PK
        b.Entity<Vuelos>().HasKey(v => v.Id);
        b.Entity<Pasajeros>().HasKey(p => p.Id);
        b.Entity<Reservas>().HasKey(r => r.Id);
        b.Entity<HistorialTickets>().HasKey(h => h.Id);

        // Índices únicos
        b.Entity<Vuelos>().HasIndex(v => v.Codigo).IsUnique();
        b.Entity<Pasajeros>().HasIndex(p => p.Documento).IsUnique();
        b.Entity<Reservas>().HasIndex(r => r.Codigo_Reserva).IsUnique();

        // Relaciones
        b.Entity<Reservas>()
          .HasOne(r => r.Pasajero)
          .WithMany(p => p.Reservas)
          .HasForeignKey(r => r.PasajeroId)
          .OnDelete(DeleteBehavior.Cascade);

        b.Entity<Reservas>()
          .HasOne(r => r.Vuelo)
          .WithMany(v => v.Reservas)
          .HasForeignKey(r => r.VueloId)
          .OnDelete(DeleteBehavior.Cascade);

        b.Entity<HistorialTickets>()
          .HasOne<Vuelos>()   // solo para FK
          .WithMany()
          .HasForeignKey(h => h.ReservaId)
          .OnDelete(DeleteBehavior.Cascade);

        // Semilla de prueba
        b.Entity<Vuelos>().HasData(
            new Vuelos
            {
                Id = 1,
                Codigo = "ST-045",
                Origen = "Bogotá",
                Destino = "Medellín",
                Salida = new DateTime(2025, 10, 15, 8, 0, 0),
                Llegada = new DateTime(2025, 10, 15, 9, 15, 0),
                Total_Sillas = 50,
                Sillas_Disponibles = 50,
                Estado = EstadoVuelo.Programado
            });
        b.Entity<Pasajeros>().HasData(
            new Pasajeros
            {
                Id = 1,
                Documento = "123456789",
                Nombre_Completo = "Juan Pérez",
                Telefono = "3001234567",
                Email = "juan@mail.com"
            });
    }
}