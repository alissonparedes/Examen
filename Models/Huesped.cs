using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models;

[Table("Huespedes")]
public class Huesped
{
    [Key, Column("huesped_id")] public int HuespedId { get; set; }
    [Required, StringLength(60), Column("nombre")] public string Nombre { get; set; }
    [Required, StringLength(60), Column("apellido")] public string Apellido { get; set; }
    [Required, EmailAddress, StringLength(120), Column("email")] public string Email { get; set; }
    [StringLength(20), Column("telefono")] public string Telefono { get; set; }

    public List<Reserva> Reservas { get; set; }
}
