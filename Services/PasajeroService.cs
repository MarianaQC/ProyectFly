using SkyTravelConsole.Data;
using SkyTravelConsole.Models;

namespace SkyTravelConsole.Services;

public class PasajeroService
{
    private readonly AppDbContext _ctx;
    public PasajeroService(AppDbContext ctx) => _ctx = ctx;

    public void Alta(Pasajeros p)
    {
        if (_ctx.Pasajero.Any(x => x.Documento == p.Documento))
            throw new Exception("Documento duplicado.");
        _ctx.Pasajero.Add(p);
        _ctx.SaveChanges();
    }

    public List<Pasajeros> Listar() => _ctx.Pasajero.ToList();

    public void Editar(Pasajeros p)
    {
        _ctx.Pasajero.Update(p);
        _ctx.SaveChanges();
    }
}