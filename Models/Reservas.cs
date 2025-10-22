using System.ComponentModel.DataAnnotations;

namespace SkyTravelConsole.Models;

public class Reservas
{
    [Key] public int Id { get; set; }

    public int PasajeroId { get; set; }
    public Pasajeros Pasajero { get; set; } = null!;

    public int VueloId { get; set; }
    public Vuelos Vuelo { get; set; } = null!;

    [MaxLength(5)]
    public string Silla { get; set; } = string.Empty;

    public EstadoReserva Estado { get; set; } = EstadoReserva.Activa;

    public DateTime Fecha_Reservacion { get; set; } = DateTime.Now;

    [MaxLength(6)]
    public string Codigo_Reserva { get; set; } = string.Empty;
}

public enum EstadoReserva
{
    Activa, Cancelada, Completada
}











/*Reservas de Vuelos (Usuario)
Permitir a un pasajero reservar un vuelo si:
La fecha del vuelo está como máximo a un mes de anticipación respecto a la fecha actual.
    El vuelo tiene asientos disponibles.
    Reducir automáticamente el número de asientos disponibles al confirmar la reserva.
    Validar que:
El pasajero no tenga más de una reserva activa para el mismo vuelo.
    Permitir cancelar una reserva (cambia el estado a Cancelada y libera el asiento).
Permitir marcar una reserva como completada una vez el vuelo haya finalizado.
    Generar un Ticket PDF con la información del vuelo y el pasajero:
Nombre del pasajero
    Documento
Código de vuelo
    Origen y destino
Fecha y hora
    Asiento asignado
    Código de reserva
Registrar un historial de generación de tickets (estado: “Generado” / “Error”).*/

/*public class Reservation
   {
       public int Id { get; set; }
       public int PassengerId { get; set; }
       public int FlightId { get; set; }
       public string Seat { get; set; }
       public string Status { get; set; } = "Activa";
       public DateTime ReservationDate { get; set; } = DateTime.Now;
       public string ReservationCode { get; set; }
   }*/