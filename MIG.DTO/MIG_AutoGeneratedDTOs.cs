using System;
using System.ComponentModel.DataAnnotations;

namespace MIG.DTO
{
    public class MIG_Usuarios_GenerarCodigo2FA_DTO
    {
        public int? iCveUsuario { get; set; }
    }
    public class MIG_Usuarios_Bloquear_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveUsuarioAdmin { get; set; }
    }
    public class MIG_Usuarios_Eliminar_DTO
    {
        public int? iCveUsuario { get; set; }
    }
    public class MIG_Usuarios_ListarBloqueados_DTO
    {
    }
    public class MIG_UsuariosAcceso_Leer_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class MIG_UsuariosAcceso_Registro_DTO
    {
        public int? iCveUsuario { get; set; }
    }
    public class MIG_Usuarios_Actualizar_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        [MaxLength(200)]
        public string? cUsuario { get; set; }
        [MaxLength(200)]
        public string? cPassword { get; set; }
        [MaxLength(200)]
        public string? cEmail { get; set; }
        [MaxLength(200)]
        public string? cNombrePersona { get; set; }
        [MaxLength(50)]
        public string? cCveDelegacion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MIG_Usuarios_Crear_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        [Required]
        [MaxLength(200)]
        public string cUsuario { get; set; }
        [Required]
        [MaxLength(200)]
        public string cPassword { get; set; }
        [MaxLength(200)]
        public string? cEmail { get; set; }
        [MaxLength(200)]
        public string? cNombrePersona { get; set; }
        [MaxLength(50)]
        public string? cCveDelegacion { get; set; }
    }
    public class MIG_Usuarios_Configurar2FA_DTO
    {
        public int? iCveUsuario { get; set; }
        public bool? activar { get; set; }
        public int? iCveUsuarioAdmin { get; set; }
    }
    public class MIG_Usuarios_Desbloquear_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveUsuarioAdmin { get; set; }
    }
    public class MIG_Usuarios_Login_DTO
    {
        [Required]
        [MaxLength(200)]
        public string cUsuario { get; set; }
        [Required]
        [MaxLength(200)]
        public string cPassword { get; set; }
        [Required]
        public string CaptchaToken { get; set; }
        [Required]
        [MaxLength(10)]
        public string CaptchaText { get; set; }
        [MaxLength(10)]
        public string? cCodigo2FA { get; set; }
    }
    public class MIG_Usuarios_Login_Response_DTO
    {
        public int iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        public string cUsuario { get; set; }
        public string cEmail { get; set; }
        public string cNombrePersona { get; set; }
        public string cCveDelegacion { get; set; }
        public bool? bActivo { get; set; }
        public bool? bBloqueado { get; set; }
        public bool? bDosFactores { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cDescRol { get; set; }
        public string cDescEstatus { get; set; }
        public string correo2FA { get; set; }
        public int? requiere2FA { get; set; }
        public string token { get; set; }
    }
    public class MIG_Usuarios_GenerarCodigo2FA_Response_DTO
    {
        public string codigo2FA { get; set; }
        public string enviadoA { get; set; }
        public DateTime? expiraEn { get; set; }
    }
    public class MIG_Usuarios_Bloquear_Response_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cUsuario { get; set; }
        public bool? bBloqueado { get; set; }
    }
    public class MIG_Usuarios_ListarBloqueados_Response_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cUsuario { get; set; }
        public string cNombrePersona { get; set; }
        public string cEmail { get; set; }
        public string cDescRol { get; set; }
        public bool? bloqueoAdmin { get; set; }
        public int? bloqueoTemporal { get; set; }
        public DateTime? dBloqueoHasta { get; set; }
        public int? iIntentosFallidos { get; set; }
        public bool? bDosFactores { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class MIG_UsuariosAcceso_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaUltimoAcceso { get; set; }
        public string cUsuario { get; set; }
        public string cNombrePersona { get; set; }
    }
    public class MIG_Usuarios_Crear_Response_DTO
    {
        public string cNombrePersona { get; set; }
    }
    public class MIG_Usuarios_Configurar2FA_Response_DTO
    {
        public int? iCveUsuario { get; set; }
        public bool? bDosFactores { get; set; }
        public string cEmail { get; set; }
    }
    public class MIG_Usuarios_Desbloquear_Response_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cUsuario { get; set; }
        public bool? bBloqueado { get; set; }
    }
    public class MIG_Usuarios_AdminListar_Response_DTO
    {
        public int iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        public string cUsuario { get; set; }
        public string cEmail { get; set; }
        public string cNombrePersona { get; set; }
        public string cCveDelegacion { get; set; }
        public bool? bActivo { get; set; }
        public bool? bDosFactores { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cDelegacion { get; set; }
        public string cLocalidad { get; set; }
        public string cDescRol { get; set; }
        public string cDescEstatus { get; set; }
    }
    public class MIG_Usuarios_AdminResetPassword_DTO
    {
        public int iCveUsuario { get; set; }
    }
    public class MIG_Usuarios_AdminReactivar_DTO
    {
        public int iCveUsuario { get; set; }
    }
}

