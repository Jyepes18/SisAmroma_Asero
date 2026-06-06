using System.ComponentModel.DataAnnotations;

namespace Models.Abonos;

public class Abono
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public decimal Monto { get; set; }
    public string? Fecha { get; set; }
}