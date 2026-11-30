using System;
namespace MIG.DTO
{
    public class Usuarios_CambiarPassword_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cPasswordActual { get; set; }
        public string cPasswordNuevo { get; set; }
    }
    public class Usuarios_ResetPasswordAdmin_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cPasswordNuevo { get; set; }
        public int? iCveUsuarioAdmin { get; set; }
    }
}

