using System;
namespace MIG.DTO
{
    public class CECIP_Observacion_Eliminar_DTO
    {
        public int? iCveObservaciones { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CECIP_EstatusHistorial_Crear_DTO
    {
        public int? iCveHistorial { get; set; }
        public int? iCveProyecto { get; set; }
        public int? iCveEstatusAnterior { get; set; }
        public int? iCveEstatusNuevo { get; set; }
        public int? iCveUsuario { get; set; }
        public string cMotivo { get; set; }
    }
    public class CECIP_Fase_Editar_DTO
    {
        public int? iCveFase { get; set; }
        public string cDescripcion { get; set; }
        public string cColor { get; set; }
        public bool? bActivo { get; set; }
    }
    public class CECIP_ProyectoAvance_LeerResumen_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_INEGI_Localidad_Leer_DTO
    {
        public string cEFE_KEY { get; set; }
        public string cMUN_KEY { get; set; }
    }
    public class CECIP_PreguntaTipoDonante_Leer_DTO
    {
        public int? iCvePregunta { get; set; }
        public int? iCveTipoDonante { get; set; }
    }
    public class CECIP_SeguimientoMetasConsolidado_2_DTO
    {
        public string cEFE_KEY { get; set; }
        public string sBusqueda { get; set; }
    }
    public class CECIP_Avance_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_EstatusHistorial_Leer_DTO
    {
        public int? iCveHistorial { get; set; }
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Observacion_Editar_DTO
    {
        public int? iCveObservaciones { get; set; }
        public string cObservacionGeneral { get; set; }
        public int? iCveEstatusObservacion { get; set; }
        public bool? bPrincipal { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CECIP_Dashboard_Leer_DTO
    {
    }
    public class CECIP_MetaSeguimiento_LeerConsolidado_DTO
    {
        public string cEFE_KEY { get; set; }
        public string sBusqueda { get; set; }
    }
    public class CECIP_ProyectoRespuesta_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCveSeccion { get; set; }
    }
    public class CECIP_ProyectoEstatus_ValidarMasivo_DTO
    {
    }
    public class CECIP_Fase_Eliminar_DTO
    {
        public int? iCveFase { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CECIP_Pregunta_Auditoria_DTO
    {
    }
    public class CECIP_Modelo_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Imagen_Eliminar_DTO
    {
        public int? iCveImagen { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CECIP_Descarte_LeerPorProyecto_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Proyecto_Actualizar_DTO
    {
        public int? iCveProyecto { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cUnidad { get; set; }
        public string cMP { get; set; }
        public int? iCapacidad { get; set; }
        public double? fSuperficie { get; set; }
        public string cDireccion { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public int? iCveEstatusProyecto { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public string cAccionesARealizar { get; set; }
        public int? iCveTipoPropiedad { get; set; }
        public int? iCveTipoCECI { get; set; }
        public string cEFE_KEY { get; set; }
        public string cMUN_KEY { get; set; }
        public string cLOC_KEY { get; set; }
        public double? fSuperficieConstruccion { get; set; }
        public bool? bRequiereSubdivision { get; set; }
        public int? iCveTipoDonante { get; set; }
        public string cRFI { get; set; }
        public string cNombreUnidadReserva { get; set; }
        public int? iCvePrioridad { get; set; }
        public DateTime? dFechaInicioProyecto { get; set; }
        public DateTime? dFechaInicioProbableObra { get; set; }
        public int? iCvePredio { get; set; }
        public string cMedioIngreso { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public string cMotivoCancelacion { get; set; }
        public DateTime? dFechaCancelacion { get; set; }
    }
    public class CECIP_Imagen_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
        public bool? bSoloPrincipal { get; set; }
        public bool? bIncluirInactivas { get; set; }
    }
    public class CECIP_Reporte_LeerRespuestas_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Meta_UpsertPorEntidad_DTO
    {
        public string cEFE_KEY { get; set; }
        public int? iTotal { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CECIP_PreguntaReserva_LeerPorSeccion3_DTO
    {
    }
    public class CECIP_Imagen_Reactivar_DTO
    {
        public int? iCveImagen { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CECIP_Reporte_LeerAvance_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_AvanceSeccion_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_ProyectoSeccionAvance_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCveSeccion { get; set; }
    }
    public class CECIP_ProyectoSeccionAvance_Actualizar_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCveSeccion { get; set; }
        public decimal? fPorcentaje { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class CECIP_Proyecto_Eliminar_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Fase_Crear_DTO
    {
        public string cDescripcion { get; set; }
        public string cColor { get; set; }
    }
    public class CECIP_INEGI_EntidadFederativa_Leer_DTO
    {
    }
    public class CECIP_Reactivo_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Estatus_CalcularDinamico_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Fase_Leer_DTO
    {
        public bool? bSoloActivas { get; set; }
    }
    public class CECIP_Meta_Leer_DTO
    {
    }
    public class CECIP_ProyectoFase_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Proyecto_Crear_DTO
    {
        public int? iCveProyecto { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cUnidad { get; set; }
        public string cMP { get; set; }
        public int? iCapacidad { get; set; }
        public double? fSuperficie { get; set; }
        public string cDireccion { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public int? iCveEstatusProyecto { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public string cAccionesARealizar { get; set; }
        public int? iCveTipoPropiedad { get; set; }
        public int? iCveTipoCECI { get; set; }
        public string cEFE_KEY { get; set; }
        public string cMUN_KEY { get; set; }
        public string cLOC_KEY { get; set; }
        public double? fSuperficieConstruccion { get; set; }
        public bool? bRequiereSubdivision { get; set; }
        public int? iCveTipoDonante { get; set; }
        public string cRFI { get; set; }
        public string cNombreUnidadReserva { get; set; }
        public int? iCvePrioridad { get; set; }
        public DateTime? dFechaInicioProyecto { get; set; }
        public DateTime? dFechaInicioProbableObra { get; set; }
        public int? iCvePredio { get; set; }
        public string cMedioIngreso { get; set; }
    }
    public class CECIP_Respuesta_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Observacion_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
        public bool? bSoloPrincipal { get; set; }
        public bool? bIncluirInactivas { get; set; }
    }
    public class CECIP_Reporte_LeerCompleto_DTO
    {
        public int? iCveProyecto { get; set; }
    }
    public class CECIP_Imagen_Crear_DTO
    {
        public int? iCveProyecto { get; set; }
        public string cRutaImagen { get; set; }
        public int? iCveUsuario { get; set; }
        public bool? bPrincipal { get; set; }
    }
    public class CECIP_Proyecto_LeerParaMapa_DTO
    {
        public string cCveDelegacion { get; set; }
    }
    public class CECIP_INEGI_Municipio_Leer_DTO
    {
        public string cEFE_KEY { get; set; }
    }
    public class CECIP_ProyectoRespuesta_Actualizar_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCveSeccion { get; set; }
        public int? iCvePregunta { get; set; }
        public int? iCveOpcionRespuesta { get; set; }
        public string cRespuestaTexto { get; set; }
        public DateTime? dFechaCompromiso { get; set; }
        public string cObservacion { get; set; }
        public DateTime? dFechaConcluido { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class CECIP_Descarte_Insertar_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCvePregunta { get; set; }
        public string cMotivoDescarte { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
    }
    public class CECIP_PreguntaDonante_LeerPorSeccion3_DTO
    {
    }
    public class CECIP_Proyecto_Leer_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCveEstatusProyecto { get; set; }
        public string cCveDelegacion { get; set; }
        public string cUnidad { get; set; }
    }
    public class CECIP_EstatusFaseRel_Leer_DTO
    {
        public int? iCveEstatus { get; set; }
        public int? iCveFase { get; set; }
    }
    public class CECIP_Observacion_Crear_DTO
    {
        public int? iCveProyecto { get; set; }
        public string cObservacion { get; set; }
        public int? iCveUsuario { get; set; }
        public bool? bPrincipal { get; set; }
    }
    public class CECIP_Observacion_Eliminar_Response_DTO
    {
        public int? Success { get; set; }
        public string Mensaje { get; set; }
    }
    public class CECIP_EstatusHistorial_Crear_Response_DTO
    {
        public string Mensaje { get; set; }
    }
    public class CECIP_Fase_Editar_Response_DTO
    {
        public int? iCveFase { get; set; }
        public string Mensaje { get; set; }
    }
    public class CECIP_INEGI_Localidad_Leer_Response_DTO
    {
        public string cEFE_KEY { get; set; }
        public string cMUN_KEY { get; set; }
        public string cLOC_KEY { get; set; }
        public string cLOCALIDAD { get; set; }
        public string cCVEGEO { get; set; }
    }
    public class CECIP_INEGI_Municipio_Leer_Response_DTO
    {
        public string cEFE_KEY { get; set; }
        public string cMUN_KEY { get; set; }
        public string cMUNICIPIO { get; set; }
        public string cCVEGEO { get; set; }
    }
    public class CECIP_PreguntaTipoDonante_Leer_Response_DTO
    {
        public int? iCvePreguntaTipoDonante { get; set; }
        public int? iCvePregunta { get; set; }
        public int? iCveTipoDonante { get; set; }
        public int? iOrden { get; set; }
        public bool? bActivo { get; set; }
        public string cDescPregunta { get; set; }
        public string cDescTipoDonante { get; set; }
    }
    public class CECIP_Avance_Leer_Response_DTO
    {
        public int? iCveSeccion { get; set; }
        public string cSeccion { get; set; }
        public string cFase { get; set; }
    }
    public class CECIP_EstatusHistorial_Leer_Response_DTO
    {
        public int? iCveHistorial { get; set; }
        public int? iCveProyecto { get; set; }
        public int? iCveEstatusAnterior { get; set; }
        public int? iCveEstatusNuevo { get; set; }
        public DateTime? dFechaCambio { get; set; }
        public int? iCveUsuario { get; set; }
        public string cMotivo { get; set; }
        public string cEstatusAnterior { get; set; }
        public string cEstatusNuevo { get; set; }
    }
    public class CECIP_Observacion_Editar_Response_DTO
    {
        public int? Success { get; set; }
        public string Mensaje { get; set; }
    }
    public class CECIP_Dashboard_Leer_Response_DTO
    {
        public int? iCveEstatusProyecto { get; set; }
        public string cDescripcion { get; set; }
        public int? iOrden { get; set; }
        public int? total { get; set; }
    }
    public class CECIP_ProyectoEstatus_ValidarMasivo_Response_DTO
    {
        public int? ProyectosActualizados { get; set; }
        public int? ProyectosSinCambio { get; set; }
        public int? ProyectosConError { get; set; }
        public int? TotalProyectosProcesados { get; set; }
    }
    public class CECIP_Fase_Eliminar_Response_DTO
    {
        public int? iCveFase { get; set; }
        public string Mensaje { get; set; }
    }
    public class CECIP_Pregunta_Auditoria_Response_DTO
    {
        public int? iCveProyecto { get; set; }
        public string cUnidad { get; set; }
        public string cMP { get; set; }
        public int? iCveTipoPropiedad { get; set; }
        public string cTipoPropiedad { get; set; }
        public int? iCveTipoDonante { get; set; }
        public string cTipoDonante { get; set; }
        public int? BD__Total_Respuestas { get; set; }
        public int? BD__Secc3_Respuestas { get; set; }
        public int? Esperadas__Total { get; set; }
        public int? Esperadas__Secc3 { get; set; }
        public int? Sobrantes__Total { get; set; }
        public int? Sobrantes__Secc3 { get; set; }
        public int? Diferencia_Total { get; set; }
        public int? Diferencia_Secc3 { get; set; }
        public string Estado { get; set; }
    }
    public class CECIP_Imagen_Eliminar_Response_DTO
    {
        public int? iCveImagenEliminada { get; set; }
        public int? iCveProyecto { get; set; }
        public string cRutaImagen { get; set; }
        public string Mensaje { get; set; }
    }
    public class CECIP_Descarte_LeerPorProyecto_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveProyecto { get; set; }
        public int? iCvePregunta { get; set; }
        public string cMotivoDescarte { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
    }
    public class CECIP_Imagen_Leer_Response_DTO
    {
        public int? iCveImagen { get; set; }
        public int? iCveProyecto { get; set; }
        public string cRutaImagen { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public bool? bPrincipal { get; set; }
        public bool? bActivo { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class CECIP_Observacion_Leer_Response_DTO
    {
        public int? iCveObservaciones { get; set; }
        public int? iCveProyecto { get; set; }
        public string cObservacionGeneral { get; set; }
        public int? iCveEstatusObservacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public bool? bPrincipal { get; set; }
        public bool? bActivo { get; set; }
    }
    public class CECIP_PreguntaReserva_LeerPorSeccion3_Response_DTO
    {
        public int? iCveCatPregunta { get; set; }
        public int? iCvePregunta { get; set; }
        public int? iOrden { get; set; }
        public string cDescripcion { get; set; }
        public string cTipo { get; set; }
        public string cAbreviatura { get; set; }
        public string cDescripcionLarga { get; set; }
        public string cEjecuta { get; set; }
        public bool? bActivo { get; set; }
        public string cEjecutaExterno { get; set; }
        public int? iCveDireccionResponsable { get; set; }
        public int? iCveSeccion { get; set; }
    }
    public class CECIP_Fase_Leer_Response_DTO
    {
        public int? iCveFase { get; set; }
        public string cDescripcion { get; set; }
        public string cColor { get; set; }
        public int? iOrden { get; set; }
        public bool? bActivo { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }
    public class CECIP_Imagen_Reactivar_Response_DTO
    {
        public int? Success { get; set; }
        public string Mensaje { get; set; }
    }
    public class CECIP_AvanceSeccion_Leer_Response_DTO
    {
        public int? iCveSeccion { get; set; }
        public string cSeccion { get; set; }
        public string cFase { get; set; }
    }
    public class CECIP_INEGI_EntidadFederativa_Leer_Response_DTO
    {
        public string cEFE_KEY { get; set; }
        public string cNOMBRE_ENTIDAD { get; set; }
    }
    public class CECIP_Reactivo_Leer_Response_DTO
    {
        public int? iCveSeccion { get; set; }
        public int? iCvePregunta { get; set; }
        public int? iOrden { get; set; }
        public string cDescripcion { get; set; }
        public string cTipo { get; set; }
        public string cAbreviatura { get; set; }
        public string cSeccion { get; set; }
        public string cDescDireccionResponsable { get; set; }
        public int? bRespondida { get; set; }
    }
    public class CECIP_ProyectoAvance_LeerResumen_Response_DTO
    {
        public string cFase { get; set; }
        public int? iTotalSecciones { get; set; }
        public int? iTotalPreguntas { get; set; }
        public int? iPreguntasRespondidas { get; set; }
    }
    public class CECIP_Meta_Leer_Response_DTO
    {
        public int? iCveMeta { get; set; }
        public string cEFE_KEY { get; set; }
        public int? iTotal { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class CECIP_Observacion_Crear_Response_DTO
    {
        public string Mensaje { get; set; }
    }
    public class CECIP_ProyectoFase_Leer_Response_DTO
    {
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class CECIP_Proyecto_Crear_Response_DTO
    {
        public int? iCveUsuarioUltimaActualizacion { get; set; }
    }
    public class CECIP_Respuesta_Leer_Response_DTO
    {
        public int? iCveProyecto { get; set; }
        public int? iCveSeccion { get; set; }
        public int? iCvePregunta { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public int? iCveOpcionRespuesta { get; set; }
        public string cRespuestaTexto { get; set; }
        public DateTime? dFechaCompromiso { get; set; }
        public string cObservacion { get; set; }
        public DateTime? dFechaConcluido { get; set; }
    }
    public class CECIP_Reporte_LeerCompleto_Response_DTO
    {
        public int? iCveProyecto { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cUnidad { get; set; }
        public string cMP { get; set; }
        public int? iCapacidad { get; set; }
        public double? fSuperficie { get; set; }
        public string cDireccion { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public int? iCveEstatusProyecto { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public string cAccionesARealizar { get; set; }
        public int? iCveTipoPropiedad { get; set; }
        public int? iCveTipoCECI { get; set; }
        public string cEFE_KEY { get; set; }
        public string cMUN_KEY { get; set; }
        public string cLOC_KEY { get; set; }
        public double? fSuperficieConstruccion { get; set; }
        public bool? bRequiereSubdivision { get; set; }
        public int? iCveTipoDonante { get; set; }
        public string cRFI { get; set; }
        public string cNombreUnidadReserva { get; set; }
        public string cEstatusProyecto { get; set; }
        public string cTipoPropiedad { get; set; }
        public string cTipoCECI { get; set; }
        public string cTipoDonante { get; set; }
        public string cMedioIngreso { get; set; }
        public DateTime? dFechaIngreso { get; set; }
        public DateTime? dFechaInicioProyecto { get; set; }
        public DateTime? dFechaInicioProbableObra { get; set; }
        public int? iCvePredio { get; set; }
        public string cMotivoCancelacion { get; set; }
        public DateTime? dFechaCancelacion { get; set; }
    }
    public class CECIP_Reporte_LeerRespuestas_Response_DTO
    {
        public int? iCveSeccion { get; set; }
        public int? iCvePregunta { get; set; }
        public string cPregunta { get; set; }
        public string cTipo { get; set; }
        public int? iOrden { get; set; }
        public string cSeccion { get; set; }
        public string cFase { get; set; }
        public int? iCveProyecto { get; set; }
        public string cRespuestaTexto { get; set; }
        public int? iCveOpcionRespuesta { get; set; }
        public string cRespuestaOpcion { get; set; }
        public DateTime? dFechaCompromiso { get; set; }
        public string cObservacion { get; set; }
        public string cEjecuta { get; set; }
        public string cEjecutaExterno { get; set; }
        public string cDescripcionLarga { get; set; }
        public DateTime? dFechaConcluido { get; set; }
    }
    public class CECIP_Descarte_Insertar_Response_DTO
    {
        public string cCVEGEO { get; set; }
    }
    public class CECIP_EstatusFaseRel_Leer_Response_DTO
    {
        public int? iCveEstatus { get; set; }
        public int? iCveFase { get; set; }
        public bool? bActivo { get; set; }
        public string cDescEstatus { get; set; }
        public string cDescFase { get; set; }
    }
    public class CECIP_PreguntaDonante_LeerPorSeccion3_Response_DTO
    {
        public int? iCvePreguntaTipoDonante { get; set; }
        public int? iCvePregunta { get; set; }
        public int? iCveTipoDonante { get; set; }
        public int? iOrden { get; set; }
        public bool? bActivo { get; set; }
    }
    public class CECIP_Proyecto_LeerParaMapa_Response_DTO
    {
        public int iCveProyecto { get; set; }
        public string? cEFE_KEY { get; set; }
        public string? cEntidadFederativaINEGI { get; set; }
        public string? cMUN_KEY { get; set; }
        public string? cMUNICIPIO { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cLocalidad { get; set; }
        public string? cUnidad { get; set; }
        public string? cMP { get; set; }
        public double? fLatitud { get; set; }
        public double? fLongitud { get; set; }
        public string? cDireccion { get; set; }
        public int? iCveEstatusProyecto { get; set; }
        public string? cEstatusProyecto { get; set; }
        public string? cIconoMapa { get; set; }
        public string? cColorMapa { get; set; }
        public int? iTotalObservaciones { get; set; }
        public decimal? fMaxPorcentajeAvance { get; set; }
        public bool? bDefase { get; set; }
        public int? iCapacidad { get; set; }
        public decimal? fSuperficie { get; set; }
        public string? cAccionesARealizar { get; set; }
    }
    public class CECIP_ProyectoDetalladoDTO
    {
        public int iCveProyecto { get; set; }
        public string? cEFE_KEY { get; set; }
        public string? cNOMBRE_ENTIDAD { get; set; }
        public string? cMunicipio { get; set; }
        public string? cUnidad { get; set; }
        public int? iCveEstatusProyecto { get; set; }
        public string? cEstatusProyecto { get; set; }
        public decimal? fPorcentajeTotal { get; set; }
        public decimal? fPorcentajeAnalisis { get; set; }
        public decimal? fPorcentajePlaneacion { get; set; }
        public decimal? fPorcentajeEjecucion { get; set; }
        public decimal? fPorcentajeOperacion { get; set; }
        public int? iDiasDesfase { get; set; }
        public string? cFaseAtorada { get; set; }
        public string? cSeccionAtorada { get; set; }
        public string? cPreguntaAtorada { get; set; }
        public string? cPreguntaAbrev { get; set; }
        public DateTime? dFechaCompromiso { get; set; }
        public string? cMotivoDescarte { get; set; }
        public bool? bDescartado { get; set; }
        public bool? bCancelado { get; set; }
        public bool? bOperando { get; set; }
        public bool? bTodasFasesCompletas { get; set; }
        public string? cFaseActual { get; set; }
        public bool? bDesfase { get; set; }
        public string? cDetalleDesfase { get; set; }
        public string? cDetalleDescarte { get; set; }
        public DateTime? dFechaDescarte { get; set; }
        public string? cDetalleCancelacion { get; set; }
        public DateTime? dFechaCancelacion { get; set; }
    }
    public class CECIP_SeguimientoMetasConsolidado_2_Response_DTO
    {
        public string? cEFE_KEY { get; set; }
        public string? cNOMBRE_ENTIDAD { get; set; }
        public int iMetaTotal { get; set; }
        public int iTotalProyectos { get; set; }
        public int iTotalRegistroInicial { get; set; }
        public int iTotalAnalisis { get; set; }
        public int iTotalPlaneacion { get; set; }
        public int iTotalEjecucion { get; set; }
        public int iTotalOperacion { get; set; }
        public int iTotalTodasFasesCompletas { get; set; }
        public int iTotalConDesfase { get; set; }
        public int iTotalDescartados { get; set; }
        public int iTotalCancelados { get; set; }
        public double fPorcentajeCumplimiento { get; set; }
        public double fPorcentajeTotalVsMeta { get; set; }
        public List<CECIP_ProyectoDetalladoDTO> proyectos { get; set; } = new();
    }
}

