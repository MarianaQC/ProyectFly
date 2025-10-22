using System.ComponentModel.DataAnnotations;

namespace SkyTravelConsole.Models;

public class Vuelos
{
    [Key] public int Id { get; set; }

    [Required, MaxLength(10)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Origen { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Destino { get; set; } = string.Empty;

    public DateTime Salida { get; set; }
    public DateTime Llegada { get; set; }

    public int Total_Sillas { get; set; }
    public int Sillas_Disponibles { get; set; }

    public EstadoVuelo Estado { get; set; } = EstadoVuelo.Programado;

    public ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}

public enum EstadoVuelo
{
    Programado, EnVuelo, Finalizado, Cancelado
}














/*Gestión de Vuelos (Administrador)
Registrar nuevos vuelos con la siguiente información:
Código de vuelo (único)
Origen
Destino
Fecha y hora de salida
Fecha y hora de llegada
Cantidad total de sillas disponibles
Editar la información de los vuelos existentes.
Validar que no se creen vuelos duplicados (por código).
Listar todos los vuelos con sus detalles.
Cambiar el estado del vuelo (Programado, En vuelo, Finalizado, Cancelado).
Permitir ver cuántos asientos siguen disponibles por vuelo.*/

/*public class Flight
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Origin { get; set; }
    public string Destination { get; set; }
    public DateTime Departure { get; set; }
    public DateTime Arrival { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public string Status { get; set; } = "Programado";
}*/