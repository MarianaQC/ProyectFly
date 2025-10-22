using System.ComponentModel.DataAnnotations;

namespace SkyTravelConsole.Models;

public class Pasajeros
{
    [Key] public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Documento { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombre_Completo { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    public ICollection<Reservas> Reservas { get; set; } = new List<Reservas>();
}










/*Gestión de Pasajeros
   Registrar pasajeros con sus datos personales:
   Nombre completo
   Documento de identidad (único)
   Teléfono
   Correo electrónico
   Editar la información de los pasajeros.
   Validar que el documento sea único.
   Listar todos los pasajeros registrados.*/
   
/*public class Passenger
   {
       public int Id { get; set; }
       public string FullName { get; set; }
       public string Document { get; set; }
       public string Phone { get; set; }
       public string Email { get; set; }
   }*/