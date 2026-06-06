namespace Models.Pedidos
{
    public class ProgramacionPaginado : ProgramacionDetalle
    {
        public decimal Total => Productos.Sum(p => p.Cantidad * p.PrecioUnitario);
    }
}
