namespace Models.Pedidos;

public class ProgramacionPlano
{
    public int PedidoId { get; set; }
    public int UsuarioId { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Empresa { get; set; } = string.Empty;
    public DateOnly FechaPedido { get; set; }
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string Presentacion { get; set; } = string.Empty;
    public string EstadoPedido { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
}