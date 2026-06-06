namespace Models.Pedidos
{
    public class RU_Programacion
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public DateOnly Fecha { get; set; }
        public List<DetalleProgramacion> DetallesPedidos { get; set; }    
    }
}
