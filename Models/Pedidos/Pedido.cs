namespace Models.Deudas
{
    public class Pedido
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; }
        public string EmpresaCliente { get; set; }
        public List<Detalle_Deuda> Detalles { get; set; }
        public decimal Total => Detalles.Sum(x => x.Cantidad * x.Precio);
    }
}