namespace Models.Pedidos
{
    public class PedidoDetalle
    {
        public int PedidoId { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Empresa { get; set; }
        public int UsuarioId { get; set; }
        public List<ProductoDetalle> Productos { get; set; }
    }
}
