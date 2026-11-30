using System;
using System.Collections.Generic;

namespace MIG.DTO
{
    public class SOP_CatalogosResponseDTO
    {
        public List<SOP_ConceptoDTO> Conceptos { get; set; } = new();
        public List<SOP_ViaContactoDTO> ViasContacto { get; set; } = new();
        public List<SOP_UsuarioSoporteDTO> Usuarios { get; set; } = new();
        public List<SOP_BaseConocimientoDTO> BaseConocimiento { get; set; } = new();
        public SOP_PerfilActualDTO? PerfilActual { get; set; }
    }

    public class SOP_ConceptoDTO
    {
        public int IdConcepto { get; set; }
        public string SC_Corta { get; set; } = string.Empty;
        public string SC_Media { get; set; } = string.Empty;
        public string SC_Larga { get; set; } = string.Empty;
        public string Ambito { get; set; } = "SIAG";
        public string? ModuloMIG { get; set; }
        public bool bActivo { get; set; } = true;
        public int TotalUsos { get; set; }
    }

    public class SOP_ViaContactoDTO
    {
        public int IdViaContacto { get; set; }
        public string VC_Corta { get; set; } = string.Empty;
        public string VC_Media { get; set; } = string.Empty;
        public string VC_Larga { get; set; } = string.Empty;
        public bool bActivo { get; set; } = true;
        public int TotalUsos { get; set; }
    }

    public class SOP_UsuarioSoporteDTO
    {
        public int IdUsuarioSoporte { get; set; }
        public int? iCveUsuario { get; set; }
        public int Perfil { get; set; } = 4;
        public string Nombre { get; set; } = string.Empty;
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Extension { get; set; }
        public string? Titulo { get; set; }
        public string? Iniciales { get; set; }
        public bool bActivo { get; set; } = true;
        public string? UsuarioLoginMIG { get; set; }
        public int? RolMIG { get; set; }
        public int TotalSoportesAtendidos { get; set; }
    }

    public class SOP_BaseConocimientoDTO
    {
        public int IdSolucionKB { get; set; }
        public int? IdConcepto { get; set; }
        public string? ConceptoCorta { get; set; }
        public string Ambito { get; set; } = "SIAG";
        public string? ModuloMIG { get; set; }
        public string TituloProblema { get; set; } = string.Empty;
        public string? PalabrasClave { get; set; }
        public string SolucionCorta { get; set; } = string.Empty;
        public string PasosSolucion { get; set; } = string.Empty;
        public int VecesUtilizada { get; set; }
        public bool PropuestaPorAgente { get; set; }
        public bool AprobadaCoordinador { get; set; } = true;
        public bool bActivo { get; set; } = true;
    }

    public class SOP_PerfilActualDTO
    {
        public int IdUsuarioSoporte { get; set; }
        public int iCveUsuario { get; set; }
        public string cUsuario { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Extension { get; set; } = "13174";
        public string Iniciales { get; set; } = "ND";
        public int Perfil { get; set; } = 4;
        public int? iCveRol { get; set; }
        public bool EsCoordinador { get; set; }
    }

    public class SOP_GuarderiaResumenDTO
    {
        public int iCveUnica { get; set; }
        public int IDG { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cDescEsquema { get; set; }
        public bool bEsquemaActivo { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cCveTurno { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cRazonSocial { get; set; }
        public string? cPREI { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public string? cDescEstatusUnidad { get; set; }
        public bool bUnidadActiva { get; set; }
        public DateTime? dFechaInicioOperacion { get; set; }
        public string? cDomicilio { get; set; }
        public string? cColonia { get; set; }
        public string? cCodigoPostal { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? NombreDirectora { get; set; }
        public string? TelefonoDirectora { get; set; }
        public string? CorreoDirectora { get; set; }
        public int TotalSoportes { get; set; }
        public int CasosAbiertos { get; set; }
        public int CasosRemedyAbiertos { get; set; }
        public DateTime? UltimaFechaSoporte { get; set; }
    }

    public class SOP_ExpedienteGuarderiaResponseDTO
    {
        public SOP_GuarderiaResumenDTO? Guarderia { get; set; }
        public List<SOP_TicketDTO> Eventos { get; set; } = new();
    }

    public class SOP_TicketDTO
    {
        public long IdTicket { get; set; }
        public int iCveUnica { get; set; }
        public int IDG { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public string? cCveEsquema { get; set; }
        public int Consecutivo { get; set; }
        public long? IdTicketPadre { get; set; }
        public int ConsecutivoCasoRaiz { get; set; }
        public int NumeroSeguimiento { get; set; }
        public string Ambito { get; set; } = "SIAG";
        public string? ModuloMIG { get; set; }
        public DateTime FechaSoporte { get; set; }
        public int IdConcepto { get; set; }
        public string? SC_Corta { get; set; }
        public string? SC_Media { get; set; }
        public int IdUsuarioSoporte { get; set; }
        public string? NombreAgenteAtendio { get; set; }
        public string? InicialesAgente { get; set; }
        public string? PersonaAtendida { get; set; }
        public string? Observacion { get; set; }
        public int IdViaContacto { get; set; }
        public string? VC_Corta { get; set; }
        public string? HoraInicio { get; set; }
        public string? HoraFin { get; set; }
        public bool Solucionado { get; set; }
        public string EstatusCaso { get; set; } = "CONCLUIDO";
        public string? Extension { get; set; }
        public string? Remedy { get; set; }
        public int? IdSolucionKB { get; set; }
        public string? TituloSolucionKB { get; set; }
        public long? IdTicketCierre { get; set; }
        public int? IdUsuarioSoporteCierre { get; set; }
        public string? NombreAgenteCierre { get; set; }
        public string? InicialesAgenteCierre { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string? ObservacionCierre { get; set; }
        public string? OrigenRegistro { get; set; }
        public DateTime? dFechaHoraCaptura { get; set; }
        public int TotalSeguimientosHilo { get; set; }
        public int TotalLlamadasSeguimiento { get; set; }
        public int DiasTranscurridos { get; set; }
    }

    public class SOP_TicketGuardarRequestDTO
    {
        public long? IdTicket { get; set; }
        public int iCveUnica { get; set; }
        public long? IdTicketPadre { get; set; }
        public string Ambito { get; set; } = "SIAG";
        public string? ModuloMIG { get; set; }
        public DateTime? FechaSoporte { get; set; }
        public int IdConcepto { get; set; }
        public int? IdUsuarioSoporte { get; set; }
        public int? iCveUsuarioAtendio { get; set; }
        public string? PersonaAtendida { get; set; }
        public string? Observacion { get; set; }
        public int IdViaContacto { get; set; } = 1;
        public string? HoraInicio { get; set; }
        public string? HoraFin { get; set; }
        public bool Solucionado { get; set; } = true;
        public string? Extension { get; set; }
        public string? Remedy { get; set; } = "0";
        public int? IdSolucionKB { get; set; }
        public bool ProponerSolucionKB { get; set; }
        public string? TituloNuevaSolucionKB { get; set; }
    }

    public class SOP_TicketGuardarResponseDTO
    {
        public long IdTicket { get; set; }
        public int Consecutivo { get; set; }
        public long? IdTicketPadre { get; set; }
        public int NumeroSeguimiento { get; set; }
        public string EstatusCaso { get; set; } = string.Empty;
        public int TotalCasosCerrados { get; set; }
        public string? FolioRemedyCerrado { get; set; }
    }

    public class SOP_TicketsFiltroDTO
    {
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? cCveDelegacion { get; set; }
        public int? iCveUnica { get; set; }
        public int? IdConcepto { get; set; }
        public int? IdUsuarioSoporte { get; set; }
        public string? Ambito { get; set; }
        public string? EstatusCaso { get; set; }
        public bool SoloRemedy { get; set; }
        public bool SoloCasosRaiz { get; set; }
        public string? Busqueda { get; set; }
    }

    public class SOP_DashboardResponseDTO
    {
        public SOP_KpiResumenDTO? Kpis { get; set; }
        public List<SOP_AgenteProductividadDTO> ProductividadAgentes { get; set; } = new();
        public List<SOP_TopConceptoDTO> TopConceptos { get; set; } = new();
        public List<SOP_TopGuarderiaDTO> TopGuarderias { get; set; } = new();
    }

    public class SOP_KpiResumenDTO
    {
        public int TotalEventos { get; set; }
        public int SoportesHoy { get; set; }
        public int CasosEnSeguimientoAbiertos { get; set; }
        public int TotalCasosRemedy { get; set; }
        public int RemedyAbiertos { get; set; }
        public int TotalConcluidos { get; set; }
        public int ConcluidosEnSeguimiento { get; set; }
        public int TotalSIAG { get; set; }
        public int TotalMIG { get; set; }
    }

    public class SOP_AgenteProductividadDTO
    {
        public int IdUsuarioSoporte { get; set; }
        public string NombreAgente { get; set; } = string.Empty;
        public string? Iniciales { get; set; }
        public string? Extension { get; set; }
        public bool bActivo { get; set; }
        public int TotalLlamadasAtendidas { get; set; }
        public int ResueltosEnPrimeraLlamada { get; set; }
        public int LlamadasSeguimientoAtendidas { get; set; }
        public int CasosCerradosEnSeguimiento { get; set; }
        public int CasosActualmenteEnSeguimiento { get; set; }
    }

    public class SOP_TopConceptoDTO
    {
        public int IdConcepto { get; set; }
        public string SC_Corta { get; set; } = string.Empty;
        public string Ambito { get; set; } = string.Empty;
        public string? ModuloMIG { get; set; }
        public int TotalIncidencias { get; set; }
        public int Solucionados { get; set; }
        public int Pendientes { get; set; }
    }

    public class SOP_TopGuarderiaDTO
    {
        public int iCveUnica { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public int TotalReportes { get; set; }
        public int CasosPendientes { get; set; }
        public int FoliosRemedy { get; set; }
        public DateTime? UltimoSoporte { get; set; }
    }

    public class SOP_CatalogoGuardarRequestDTO
    {
        public string TipoCatalogo { get; set; } = "CONCEPTO";
        public int? Id { get; set; }
        public string? Corta { get; set; }
        public string? Media { get; set; }
        public string? Larga { get; set; }
        public string? Ambito { get; set; } = "SIAG";
        public string? ModuloMIG { get; set; }
        public bool bActivo { get; set; } = true;
        public int Perfil { get; set; } = 4;
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public string? Extension { get; set; }
        public string? Titulo { get; set; }
        public string? Iniciales { get; set; }
        public string? UsuarioLogin { get; set; }
        public string? Contrasena { get; set; }
        public int? IdConceptoKB { get; set; }
        public string? PalabrasClave { get; set; }
    }

    public class SOP_CatalogoGuardarResponseDTO
    {
        public int IdGuardado { get; set; }
        public bool Exito { get; set; }
    }

    public class SOP_ImportacionRequestDTO
    {
        public string TipoImportacion { get; set; } = "TICKETS";
        public string? NombreArchivo { get; set; }
        public string JsonPayload { get; set; } = "[]";
        public int? iCveUsuario { get; set; }
    }

    public class SOP_ImportacionResponseDTO
    {
        public int TotalLeidos { get; set; }
        public int TotalInsertados { get; set; }
        public int TotalActualizados { get; set; }
        public int TotalOmitidos { get; set; }
    }

    public class SOP_BitacoraImportacionDTO
    {
        public int IdImportacion { get; set; }
        public string TipoImportacion { get; set; } = string.Empty;
        public string? NombreArchivo { get; set; }
        public int TotalLeidos { get; set; }
        public int TotalInsertados { get; set; }
        public int TotalActualizados { get; set; }
        public int TotalOmitidos { get; set; }
        public int? iCveUsuario { get; set; }
        public string? UsuarioImporto { get; set; }
        public string? Resumen { get; set; }
        public DateTime dFechaImportacion { get; set; }
    }
}
