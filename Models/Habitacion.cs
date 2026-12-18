using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models;

[Table("Habitaciones")]
public class Habitacion
{
    [Key, Column("habitacion_id")] public int HabitacionId { get; set; }
    [Required, StringLength(10), Column("numero")] public string Numero { get; set; }
    [Required, StringLength(30), Column("tipo")] public string Tipo { get; set; }
    [Range(0.01, 100000), Column("precio")] public decimal Precio { get; set; }
    [Column("disponible")] public bool Disponible { get; set; } = true;

    public List<Reserva> Reservas { get; set; }
}
