namespace Models.Deudas
{
    public class Detalle_Pedido
    {
        public int DeudaId { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}
