namespace Models.Usuarios
{
    public class RU_Usuario
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string? Empresa { get; set; }
        public string? Documento { get; set; }
        public string? Correo { get; set; }
        public string Contrasena { get; set; }
        public string Telefono { get; set; }
        public string Ubicacion { get; set; }
        public int Rol { get; set; }
    }
}
