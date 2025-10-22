namespace SkyTravelConsole.Models;

public class HistorialTickets
{
    public int Id { get; set; }
    public int ReservaId { get; set; }          // FK a Reservas
    public DateTime Fecha_Compra { get; set; }
    public string Estado { get; set; } = "Generado"; // Generado | Error
    public string? ErrorMessage { get; set; }
    public string RutaPdf { get; set; } = string.Empty;
}










/*TicketHistory.cs
    csharp
public class TicketHistory
{
    public int Id { get; set; }
    public string ReservationCode { get; set; }
    public DateTime GeneratedAt { get; set; }
    public string Status { get; set; }
    public string ErrorMessage { get; set; } = "";
}*/