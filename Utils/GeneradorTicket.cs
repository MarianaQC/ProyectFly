
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkyTravelConsole.Models;


namespace SkyTravelConsole.Utils;

public static class GeneradorTicket
{
    public static void GenerarTicket (Reservas res, Pasajeros p, Vuelos f, string archivo)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A6);
                page.Margin(1, Unit.Centimetre);
                page.Header().Text("SKYTRAVEL - TICKET DE VUELO").Bold().FontSize(14);
                page.Content().Column(col =>
                {
                    col.Item().Text($"Pasajero: {p.Nombre_Completo}");
                    col.Item().Text($"Documento: {p.Documento}");
                    col.Item().Text($"Vuelo: {f.Codigo}");
                    col.Item().Text($"Origen: {f.Origen}");
                    col.Item().Text($"Destino: {f.Destino}");
                    col.Item().Text($"Fecha de Salida: {f.Salida:yyyy-MM-dd HH:mm}");
                    col.Item().Text($"Asiento: {res.Silla}");
                    col.Item().Text($"Código de Reserva: {res.Codigo_Reserva}");
                    col.Item().Text($"Estado del Ticket: {res.Estado}");
                });
                page.Footer().AlignCenter().Text("¡Buen viaje!");
            });
        }).GeneratePdf(archivo);
    }
}


/*📄 Ejemplo de Ticket PDF
SKYTRAVEL - TICKET DE VUELO

Pasajero: Juan Pérez
Documento: 123456789
Vuelo: ST-045
Origen: Bogotá
Destino: Medellín
Fecha de salida: 2025-10-15 08:00
Asiento: 12B
Código de reserva: 8F2A9C
Estado del ticket: Generado*/