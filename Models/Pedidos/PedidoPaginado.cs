namespace Models.Pedidos
{
    public class PedidoPaginado : PedidoDetalle
    {
        public decimal Total => Productos.Sum(p => p.Cantidad * p.PrecioUnitario);
    }
}
