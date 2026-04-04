namespace Models.Pedidos
{
    public class RU_Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public List<DetallePedido> DetallesPedidos { get; set; }    
    }
}
