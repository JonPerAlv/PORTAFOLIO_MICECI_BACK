using System;
namespace MIG.DTO
{
    public class VAC_VacunaAplicada_Eliminar_DTO
    {
        public int? iCveVacuna { get; set; }
    }
    public class VAC_VacunaAplicada_Leer_DTO
    {
        public int? iCveVacuna { get; set; }
        public int? iCvePersona { get; set; }
        public int? iCveEnfermedad { get; set; }
    }
    public class VAC_VacunaAplicada_Crear_DTO
    {
        public int? iCveVacuna { get; set; }
        public int? iCvePersona { get; set; }
        public int? iCveEnfermedad { get; set; }
        public int? iCveReactivo { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public string cObservaciones { get; set; }
    }
    public class VAC_VacunaAplicada_Actualizar_DTO
    {
        public int? iCveVacuna { get; set; }
        public int? iCveEnfermedad { get; set; }
        public int? iCveReactivo { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public string cObservaciones { get; set; }
    }
    public class VAC_JustificacionNoVacuna_Eliminar_DTO
    {
        public int? iCveJustificacion { get; set; }
    }
    public class VAC_JustificacionNoVacuna_Actualizar_DTO
    {
        public int? iCveJustificacion { get; set; }
        public int? iCveEnfermedad { get; set; }
        public int? iCveMotivo { get; set; }
        public string cMotivoOtro { get; set; }
    }
    public class VAC_JustificacionNoVacuna_Crear_DTO
    {
        public int? iCveJustificacion { get; set; }
        public int? iCvePersona { get; set; }
        public int? iCveEnfermedad { get; set; }
        public int? iCveMotivo { get; set; }
        public string cMotivoOtro { get; set; }
    }
    public class VAC_JustificacionNoVacuna_Leer_DTO
    {
        public int? iCveJustificacion { get; set; }
        public int? iCvePersona { get; set; }
        public int? iCveEnfermedad { get; set; }
    }
    public class VAC_VacunaAplicada_Leer_Response_DTO
    {
        public int? iCveVacuna { get; set; }
        public int? iCvePersona { get; set; }
        public int? iCveEnfermedad { get; set; }
        public int? iCveReactivo { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public string cObservaciones { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public string cDescEnfermedad { get; set; }
        public string cNombreReactivo { get; set; }
        public string cDescripcionReactivo { get; set; }
    }
    public class VAC_VacunaAplicada_Crear_Response_DTO
    {
        public string Mensaje { get; set; }
    }
    public class VAC_JustificacionNoVacuna_Crear_Response_DTO
    {
        public string Mensaje { get; set; }
    }
    public class VAC_JustificacionNoVacuna_Leer_Response_DTO
    {
        public int? iCveJustificacion { get; set; }
        public int? iCvePersona { get; set; }
        public int? iCveEnfermedad { get; set; }
        public int? iCveMotivo { get; set; }
        public string cMotivoOtro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public string cDescEnfermedad { get; set; }
        public string cMotivo { get; set; }
    }
}

