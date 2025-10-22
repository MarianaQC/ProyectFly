using Microsoft.EntityFrameworkCore;
using SkyTravelConsole.Data;
using SkyTravelConsole.Models;
using SkyTravelConsole.Services;
using SkyTravelConsole.Utils;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var context = new AppDbContext();
var vueloSrv = new VueloService(context);
var pasSrv = new PasajeroService(context);
var resSrv = new ReservaService(context);

// ---------- Métodos auxiliares ----------
static Vuelos LeerVueloDesdeConsola()
{
    Console.Write("Código: "); var c = Console.ReadLine()!;
    Console.Write("Origen: "); var o = Console.ReadLine()!;
    Console.Write("Destino: "); var d = Console.ReadLine()!;
    Console.Write("Salida (yyyy-MM-dd HH:mm): "); var s = DateTime.Parse(Console.ReadLine()!);
    Console.Write("Llegada (yyyy-MM-dd HH:mm): "); var l = DateTime.Parse(Console.ReadLine()!);
    Console.Write("Total sillas: "); var t = int.Parse(Console.ReadLine()!);
    return new Vuelos
    {
        Codigo = c,
        Origen = o,
        Destino = d,
        Salida = s,
        Llegada = l,
        Total_Sillas = t,
        Sillas_Disponibles = t
    };
}

static Pasajeros LeerPasajeroDesdeConsola()
{
    Console.Write("Documento: "); var d = Console.ReadLine()!;
    Console.Write("Nombre completo: "); var n = Console.ReadLine()!;
    Console.Write("Teléfono: "); var t = Console.ReadLine()!;
    Console.Write("Email: "); var e = Console.ReadLine()!;
    return new Pasajeros { Documento = d, Nombre_Completo = n, Telefono = t ?? "", Email = e ?? "" };
}

// ---------- Bucle principal ----------
while (true)
{
    Console.Clear();
    Console.WriteLine("=== SKYTRAVEL ===");
    Console.WriteLine("1 Registrar vuelo");
    Console.WriteLine("2 Listar vuelos");
    Console.WriteLine("3 Cambiar estado vuelo");
    Console.WriteLine("4 Registrar pasajero");
    Console.WriteLine("5 Listar pasajeros");
    Console.WriteLine("6 Hacer reserva");
    Console.WriteLine("7 Cancelar reserva");
    Console.WriteLine("8 Generar ticket PDF");
    Console.WriteLine("0 Salir");
    Console.Write("Opción: ");
    var op = Console.ReadLine();
    try
    {
        switch (op)
        {
            case "1":
                var v = LeerVueloDesdeConsola();
                vueloSrv.Alta(v);
                Console.WriteLine("Vuelo registrado.");
                break;
            case "2":
                foreach (var x in vueloSrv.Listar())
                    Console.WriteLine($"{x.Codigo} {x.Origen}->{x.Destino} {x.Salida:g}  Libres:{x.Sillas_Disponibles}  {x.Estado}");
                break;
            case "3":
                Console.Write("Código vuelo: "); var cod = Console.ReadLine()!;
                Console.WriteLine("1 Programado 2 EnVuelo 3 Finalizado 4 Cancelado");
                var est = (EstadoVuelo)(int.Parse(Console.ReadLine()!) - 1);
                vueloSrv.CambiarEstado(cod, est);
                Console.WriteLine("Estado cambiado.");
                break;
            case "4":
                var p = LeerPasajeroDesdeConsola();
                pasSrv.Alta(p);
                Console.WriteLine("Pasajero registrado.");
                break;
            case "5":
                foreach (var x in pasSrv.Listar())
                    Console.WriteLine($"{x.Documento}  {x.Nombre_Completo}  {x.Email}");
                break;
            case "6":
                Console.Write("Documento pasajero: "); var doc = Console.ReadLine()!;
                Console.Write("Código vuelo: "); var cv = Console.ReadLine()!;
                resSrv.CrearReserva(doc, cv);
                Console.WriteLine("Reserva creada.");
                break;
            case "7":
                Console.Write("Código reserva: "); var cr = Console.ReadLine()!;
                resSrv.CancelarReserva(cr);
                Console.WriteLine("Reserva cancelada.");
                break;
            case "8":
                Console.Write("Código reserva: "); var cr2 = Console.ReadLine()!;
                var res = resSrv.BuscarConIncludes(cr2);
                if (res == null) { Console.WriteLine("No encontrada"); break; }
                var archivo = $"ticket_{res.Codigo_Reserva}.pdf";
                try
                {
                    GeneradorTicket.GenerarTicket(res, res.Pasajero, res.Vuelo, archivo);
                    context.HistorialTicket.Add(new HistorialTickets
                    {
                        ReservaId = res.Id,
                        Fecha_Compra = DateTime.Now,
                        Estado = "Generado",
                        RutaPdf = archivo
                    });
                    context.SaveChanges();
                    Console.WriteLine($"Ticket guardado: {archivo}");
                }
                catch (Exception ex)
                {
                    context.HistorialTicket.Add(new HistorialTickets
                    {
                        ReservaId = res.Id,
                        Fecha_Compra = DateTime.Now,
                        Estado = "Error",
                        ErrorMessage = ex.Message,
                        RutaPdf = ""
                    });
                    context.SaveChanges();
                    Console.WriteLine("Error al generar PDF: " + ex.Message);
                }
                break;
            case "0": return;
            default: Console.WriteLine("Opción no válida"); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
    Console.WriteLine("\nPresione una tecla para continuar...");
    Console.ReadKey();
}