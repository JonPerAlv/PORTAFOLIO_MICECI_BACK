using System;
namespace MIG.DTO
{
    public class RUN_CapacidadUnidad_EliminarTodo_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class RUN_Capacidad_LeerPorDelegacion_DTO
    {
        public string cCveDelegacion { get; set; }
    }
    public class RUN_PreparaInformacion_DTO
    {
    }
    public class RUN_CapacidadxSala_Actualizar_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
    }
    public class RUN_CapacidadSala_Eliminar_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveSala { get; set; }
        public string cCveTurno { get; set; }
    }
    public class RUN_CapacidadSala_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
    }
    public class RUN_Capacidad_LeerPorUnidad_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class RUN_Capacidad_LeerLista_DTO
    {
    }
    public class RUN_CapacidadxSala_Eliminar_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
    }
    public class RUN_RptListaGuarderiasCercanas_DTO
    {
        public int? p_nCveUnica { get; set; }
        public double? p_dDistancia { get; set; }
    }
    public class RUN_CapacidadxSala_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
    }
    public class RUN_CapacidadSala_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveSala { get; set; }
        public string cCveTurno { get; set; }
    }
    public class RUN_RptListaGuarderiasCercanasUbicacionFija_DTO
    {
        public double? p_Lat1 { get; set; }
        public double? p_Lon1 { get; set; }
        public double? p_dDistancia { get; set; }
    }
    public class RUN_CapacidadxSala_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
    }
    public class RUN_CapacidadSala_Actualizar_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
    }
    public class RUN_Capacidad_LeerPorDelegacion_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cDescSala { get; set; }
        public string cNombreGuarderia { get; set; }
    }
    public class RUN_CapacidadxSala_Actualizar_Response_DTO
    {
        public string cNombreGuarderia { get; set; }
    }
    public class RUN_CapacidadxSala_Crear_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class RUN_CapacidadSala_Eliminar_Response_DTO
    {
        public string cNombreGuarderia { get; set; }
    }
    public class RUN_CapacidadSala_Crear_Response_DTO
    {
        public string cNombreGuarderia { get; set; }
    }
    public class RUN_CapacidadxSala_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cSalaDesc { get; set; }
    }
    public class RUN_Capacidad_LeerLista_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cDescSala { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cDescDelegacion { get; set; }
        public string cDescLocalidad { get; set; }
        public string cDescEsquema { get; set; }
    }
    public class RUN_CapacidadxSala_Eliminar_Response_DTO
    {
        public string cDescEsquema { get; set; }
    }
    public class RUN_Capacidad_LeerPorUnidad_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cDescSala { get; set; }
    }
    public class RUN_CapacidadSala_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCveTurno { get; set; }
        public int? iCveSala { get; set; }
        public int? iCapacidadInstalada { get; set; }
        public int? iCapacidadInscripcion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class RUN_CapacidadSala_Actualizar_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }

    public class ReporteExcelRequestDTO
    {
        public int? iCveUnica { get; set; }
        public double? nLatitud { get; set; }
        public double? nLongitud { get; set; }
        public double iDistancia { get; set; }
    }
}

