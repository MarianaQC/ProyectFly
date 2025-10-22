using Microsoft.EntityFrameworkCore;
using SkyTravelConsole.Data;
using SkyTravelConsole.Models;

namespace SkyTravelConsole.Services;

public class ReservaService
{
    private readonly AppDbContext _ctx;
    public ReservaService(AppDbContext ctx) => _ctx = ctx;

    public void CrearReserva(string documento, string codigoVuelo)
    {
        var pas = _ctx.Pasajero.FirstOrDefault(p => p.Documento == documento)
                  ?? throw new Exception("Pasajero no registrado.");
        var vuelo = _ctx.Vuelo.FirstOrDefault(v => v.Codigo == codigoVuelo)
                    ?? throw new Exception("Vuelo no encontrado.");

        if ((vuelo.Salida - DateTime.Now).TotalDays > 30)
            throw new Exception("Solo se permiten reservas hasta 30 días antes.");
        if (vuelo.Sillas_Disponibles <= 0)
            throw new Exception("No hay asientos disponibles.");
        if (_ctx.Reserva.Any(r => r.PasajeroId == pas.Id && r.VueloId == vuelo.Id && r.Estado == EstadoReserva.Activa))
            throw new Exception("Ya existe una reserva activa para este vuelo.");

        var silla = $"{vuelo.Total_Sillas - vuelo.Sillas_Disponibles + 1}{(char)('A' + new Random().Next(0, 6))}";

        var res = new Reservas
        {
            PasajeroId = pas.Id,
            VueloId = vuelo.Id,
            Silla = silla,
            Codigo_Reserva = Guid.NewGuid().ToString("N")[..6].ToUpper()
        };

        vuelo.Sillas_Disponibles--;
        _ctx.Reserva.Add(res);
        _ctx.SaveChanges();
    }

    public void CancelarReserva(string codigoReserva)
    {
        var res = _ctx.Reserva
                     .Include(r => r.Vuelo)
                     .FirstOrDefault(r => r.Codigo_Reserva == codigoReserva);
        if (res == null || res.Estado != EstadoReserva.Activa)
            throw new Exception("Reserva no encontrada o ya cancelada/completada.");

        res.Estado = EstadoReserva.Cancelada;
        res.Vuelo.Sillas_Disponibles++;
        _ctx.SaveChanges();
    }

    public Reservas? BuscarConIncludes(string codigoReserva) =>
        _ctx.Reserva
            .Include(r => r.Pasajero)
            .Include(r => r.Vuelo)
            .FirstOrDefault(r => r.Codigo_Reserva == codigoReserva);
}










