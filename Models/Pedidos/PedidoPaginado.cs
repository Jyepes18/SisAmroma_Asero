namespace Models.Pedidos
{
    public class PedidoPaginado
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string NombreProducto { get; set; }
        public string Presentacion { get; set; }
        public string Estado { get; set; }
        public int Cantidad { get; set; }
    }
}
