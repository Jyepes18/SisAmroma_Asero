namespace Models.Deudas;

public class ObtenerPedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; }
    public decimal Total { get; set; }
    public int? FacturaId { get; set; }
    public IList<Detalle_Pedido> DetallePedidos { get; set; }   
}