using Models.Productos;

namespace Models.Abonos;

public class ObtnerAbono
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
    public Producto Producto { get; set; }
}