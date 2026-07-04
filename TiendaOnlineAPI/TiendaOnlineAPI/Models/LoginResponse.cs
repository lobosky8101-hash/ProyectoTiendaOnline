namespace TiendaOnlineAPI.Models
{
    public class LoginResponse
    {
        public string? mensaje { get; set; }
        public string? token { get; set; }
        public DateTime Expira { get; set; }
        public UsuarioRespuesta usuario { get; set; } = new UsuarioRespuesta();
    }

    public class UsuarioRespuesta
    {
        public int id { get; set; }
        public string? Usuario { get; set; }
        public string? Correo { get; set; }
    }
}
