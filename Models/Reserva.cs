using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelApp.Models;

[Table("Reservas")]
public class Reserva
{
    [Key, Column("reserva_id")] public int ReservaId { get; set; }
    [Column("habitacion_id")] public int HabitacionId { get; set; }
    [Column("huesped_id")] public int HuespedId { get; set; }
    [DataType(DataType.Date), Column("fecha_entrada")] public DateTime FechaEntrada { get; set; }
    [DataType(DataType.Date), Column("fecha_salida")] public DateTime FechaSalida { get; set; }
    [Column("total")] public decimal Total { get; set; }
    [Column("estado")] public string Estado { get; set; } = "Activa";

    public Habitacion Habitacion { get; set; }
    public Huesped Huesped { get; set; }
}
