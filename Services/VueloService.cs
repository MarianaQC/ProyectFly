using SkyTravelConsole.Data;
using SkyTravelConsole.Models;
using Microsoft.EntityFrameworkCore;

namespace SkyTravelConsole.Services;

public class VueloService
{
    private readonly AppDbContext _ctx;
    public VueloService(AppDbContext ctx) => _ctx = ctx;

    public void Alta(Vuelos v)
    {
        if (_ctx.Vuelo.Any(x => x.Codigo == v.Codigo))
            throw new Exception("Código de vuelo duplicado.");
        _ctx.Vuelo.Add(v);
        _ctx.SaveChanges();
    }

    public List<Vuelos> Listar() => _ctx.Vuelo.Include(v => v.Reservas).ToList();

    public void Editar(Vuelos v)
    {
        _ctx.Vuelo.Update(v);
        _ctx.SaveChanges();
    }

    public void CambiarEstado(string codigo, EstadoVuelo nuevo)
    {
        var v = _ctx.Vuelo.First(v => v.Codigo == codigo);
        v.Estado = nuevo;
        _ctx.SaveChanges();
    }
}