namespace TiendaOnlineAPI.Models
{
    public class UsuarioLogin
    {
        public int Id { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool Estado { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime? UltimoLogin { get; set; }
    }
}
