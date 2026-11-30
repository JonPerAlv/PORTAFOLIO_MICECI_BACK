using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace MIG.DTO
{
    public class GEN_NinoUnidad_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class GEN_NinoUnidad_Crear_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveCatEstatusNino { get; set; }
        public string cDiagnosticoIngreso { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public DateTime? dFechaBaja { get; set; }
    }
    public class GEN_Unidad_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cRazonSocial { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public DateTime? dFechaInicioOperacion { get; set; }
    }
    public class GEN_Persona_Actualizar_DTO
    {
        public int? iCveRegistroPersona { get; set; }
        [MaxLength(18)]
        public string? cCURP { get; set; }
        [MaxLength(200)]
        public string? cPrimerApellido { get; set; }
        [MaxLength(200)]
        public string? cSegundoApellido { get; set; }
        [MaxLength(200)]
        public string? cNombre { get; set; }
        public bool? bCURPCorrecta { get; set; }
        public bool? bCurpValida { get; set; }
        public bool? bActivo { get; set; }
    }
    public class GEN_Usuario_Verificar2FA_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cCodigo { get; set; }
    }
    public class GEN_Usuario_ResetPasswordAdmin_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cPasswordNuevo { get; set; }
        public int? iCveUsuarioAdmin { get; set; }
    }
    public class GEN_RolOperacion_Crear_DTO
    {
        public int? iCveRolOperacion { get; set; }
        public int? iCveRol { get; set; }
        public int? iCvePagina { get; set; }
        public bool? bAcceso { get; set; }
        public bool? bConsulta { get; set; }
        public bool? bRegistro { get; set; }
        public bool? bActualizacion { get; set; }
        public bool? bObservaciones { get; set; }
        public bool? bReportes { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
    }
    public class GEN_Unidad_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public string cTexto { get; set; }
    }
    public class GEN_UsuarioAcceso_Registrar_DTO
    {
        public int? iCveUsuario { get; set; }
    }
    public class GEN_PersonalUnidad_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
    }
    public class GEN_UnidadDomicilio_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public string cCalle { get; set; }
        public string cNumeroExterior { get; set; }
        public string cColonia { get; set; }
        public string cCodigoPostal { get; set; }
        public string cNumeroTelefonico { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class GEN_Persona_LeerPorCURP_DTO
    {
        public string cCURP { get; set; }
    }
    public class GEN_Persona_Eliminar_DTO
    {
        public int? iCveRegistroPersona { get; set; }
    }
    public class GEN_Unidad_Actualizar_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cRazonSocial { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public DateTime? dFechaInicioOperacion { get; set; }
        public DateTime? dFechaFinOperacion { get; set; }
    }
    public class GEN_Usuario_ListarPorDelegacion_DTO
    {
        public string cCveDelegacion { get; set; }
        public int? iCveUsuario { get; set; }
        public bool? bTodos { get; set; }
    }
    public class GEN_PersonalUnidad_Crear_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveCatEstatusPersonal { get; set; }
        public int? iCveCatPuesto { get; set; }
    }
    public class GEN_PersonalUnidad_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class GEN_Persona_Crear_DTO
    {
        public int? iCveRegistroPersona { get; set; }
        public string cCURP { get; set; }
        public string cPrimerApellido { get; set; }
        public string cSegundoApellido { get; set; }
        public string cNombre { get; set; }
        public bool? bCURPCorrecta { get; set; }
        public bool? bCurpValida { get; set; }
    }
    public class GEN_NinoUnidad_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
    }
    public class GEN_AuditoriaNombreSP_DTO
    {
    }
    public class GEN_PersonalUnidad_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveCatEstatusPersonal { get; set; }
        public int? iCveCatPuesto { get; set; }
    }
    public class GEN_CatPuesto_Leer_DTO
    {
        public bool? bSoloActivos { get; set; }
    }
    public class GEN_CatPuesto_Crear_DTO
    {
        public string cDescPuesto { get; set; } = null!;
        public bool? bActivo { get; set; } = true;
        public bool? bPuestoCLIC { get; set; } = false;
    }
    public class GEN_CatPuesto_Actualizar_DTO
    {
        public int iCveCatPuesto { get; set; }
        public string? cDescPuesto { get; set; }
        public bool? bActivo { get; set; }
        public bool? bPuestoCLIC { get; set; }
    }
    public class GEN_Usuario_Login_DTO
    {
        [Required]
        [MaxLength(200)]
        public string cUsuario { get; set; }
        [Required]
        [MaxLength(200)]
        public string cPassword { get; set; }
    }
    public class GEN_Persona_Leer_DTO
    {
        public int? iCveRegistroPersona { get; set; }
        public string cCURP { get; set; }
        public string cNombre { get; set; }
        public string cPrimerApellido { get; set; }
    }
    public class GEN_PasswordMigrar_DTO
    {
        public int? iLote { get; set; }
    }
    public class GEN_UnidadDomicilio_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public bool? bSoloActivo { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class GEN_RolOperacion_Actualizar_DTO
    {
        public int? iCveRolOperacion { get; set; }
        public bool? bAcceso { get; set; }
        public bool? bConsulta { get; set; }
        public bool? bRegistro { get; set; }
        public bool? bActualizacion { get; set; }
        public bool? bObservaciones { get; set; }
        public bool? bReportes { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class GEN_AuditoriaLogin_DTO
    {
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaDesde { get; set; }
        public DateTime? dFechaHasta { get; set; }
        public int? iTopN { get; set; }
    }
    public class GEN_Unidad_Eliminar_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class GEN_UnidadDomicilio_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string cCalle { get; set; }
        public string cNumeroExterior { get; set; }
        public string cColonia { get; set; }
        public string cCodigoPostal { get; set; }
        public string cCodigoPostalSEPOMEX { get; set; }
        public string cEsquina { get; set; }
        public string cEntreCalle { get; set; }
        public string cYCalle { get; set; }
        public string cMunicipio_Demarcacion { get; set; }
        public string cNumeroTelefonico { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
    }
    public class GEN_UsuarioGuarderia_Reactivar_DTO
    {
        public int? iCveUsuario { get; set; }
    }
    public class GEN_Usuario_Leer_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class GEN_RolOperacion_Eliminar_DTO
    {
        public int? iCveRolOperacion { get; set; }
    }
    public class GEN_NinoUnidad_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveCatEstatusNino { get; set; }
        public string cDiagnosticoIngreso { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public DateTime? dFechaBaja { get; set; }
    }
    public class GEN_UnidadDomicilio_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class GEN_Usuario_CambiarPassword_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cPasswordActual { get; set; }
        public string cPasswordNuevo { get; set; }
    }
    public class GEN_Unidad_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cDescEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cRazonSocial { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public string cDescEstatusUnidad { get; set; }
        public DateTime? dFechaInicioOperacion { get; set; }
        public DateTime? dFechaFinOperacion { get; set; }
    }
    public class GEN_Unidad_Actualizar_Response_DTO
    {
        public DateTime? dFechaFinOperacion { get; set; }
    }
    public class GEN_Usuario_ListarPorDelegacion_Response_DTO
    {
        public int? iCveUsuario { get; set; }
        public string cUsuario { get; set; }
        public string cNombrePersona { get; set; }
        public string cEmail { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public int? iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cRazonSocial { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public int? iCveRol { get; set; }
        public string cDescRol { get; set; }
        public bool? bActivo { get; set; }
        public bool? bBloqueado { get; set; }
        public bool? bDosFactores { get; set; }
        public int? iIntentosFallidos { get; set; }
        public int? bloqueadoTemporal { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class GEN_PersonalUnidad_Crear_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class GEN_Persona_Crear_Response_DTO
    {
        public int iCveRegistroPersona { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class GEN_UnidadDomicilio_Actualizar_Response_DTO
    {
        public DateTime? dFechaFinOperacion { get; set; }
    }
    public class GEN_AuditoriaNombreSP_Response_DTO
    {
        public string Esquema { get; set; }
        public string NombreSP { get; set; }
        public string Problema { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
    public class GEN_Persona_Leer_Response_DTO
    {
        public int? iCveRegistroPersona { get; set; }
        public string cCURP { get; set; }
        public string cPrimerApellido { get; set; }
        public string cSegundoApellido { get; set; }
        public string cNombre { get; set; }
        public bool? bCURPCorrecta { get; set; }
        public bool? bCurpValida { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class GEN_UnidadDomicilio_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; }
        public bool? bActivo { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string cDescEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string cCalle { get; set; }
        public string cNumeroExterior { get; set; }
        public string cColonia { get; set; }
        public string cCodigoPostal { get; set; }
        public string cCodigoPostalSEPOMEX { get; set; }
        public string cEsquina { get; set; }
        public string cEntreCalle { get; set; }
        public string cYCalle { get; set; }
        public string cMunicipio_Demarcacion { get; set; }
        public string cNumeroTelefonico { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
    }
    public class GEN_Unidad_Eliminar_Response_DTO
    {
        public double? fLongitud { get; set; }
    }
    public class GEN_UnidadDomicilio_Crear_Response_DTO
    {
        public double? fLongitud { get; set; }
    }
    public class GEN_UsuarioGuarderia_Reactivar_Response_DTO
    {
        public int? resultado { get; set; }
        public string mensaje { get; set; }
    }
    public class GEN_Usuario_Leer_Response_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRol { get; set; }
        public int? iCveEstatus { get; set; }
        public string cUsuario { get; set; }
        [JsonIgnore]
        public string cPassword { get; set; }
        public string cEmail { get; set; }
        public string cNombrePersona { get; set; }
        public string cCveDelegacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public bool? bActivo { get; set; }
        public int? iIntentosFallidos { get; set; }
        public DateTime? dBloqueoHasta { get; set; }
        public bool? bBloqueado { get; set; }
        public bool? bDosFactores { get; set; }
        [JsonIgnore]
        public string cCodigo2FA { get; set; }
        public DateTime? dFechaExpiracion2FA { get; set; }
        [JsonIgnore]
        public string cPasswordHash { get; set; }
        [JsonIgnore]
        public string cPasswordSalt { get; set; }
        public string cDescRol { get; set; }
        public string cDescEstatus { get; set; }
    }
    public class GEN_UnidadDomicilio_Eliminar_Response_DTO
    {
        public string cDescEstatus { get; set; }
    }
}

