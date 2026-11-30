using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface ICECIPRepository
    {
        Task<List<CECIP_Observacion_Eliminar_Response_DTO>> CECIP_Observacion_Eliminar(CECIP_Observacion_Eliminar_DTO item);
        Task<List<CECIP_EstatusHistorial_Crear_Response_DTO>> CECIP_EstatusHistorial_Crear(CECIP_EstatusHistorial_Crear_DTO item);
        Task<List<CECIP_Fase_Editar_Response_DTO>> CECIP_Fase_Editar(CECIP_Fase_Editar_DTO item);
        Task<List<CECIP_ProyectoAvance_LeerResumen_Response_DTO>> CECIP_ProyectoAvance_LeerResumen(CECIP_ProyectoAvance_LeerResumen_DTO item);
        Task<List<CECIP_INEGI_Localidad_Leer_Response_DTO>> CECIP_INEGI_Localidad_Leer(CECIP_INEGI_Localidad_Leer_DTO item);
        Task<List<CECIP_PreguntaTipoDonante_Leer_Response_DTO>> CECIP_PreguntaTipoDonante_Leer(CECIP_PreguntaTipoDonante_Leer_DTO item);
        Task<List<CECIP_SeguimientoMetasConsolidado_2_Response_DTO>> CECIP_SeguimientoMetasConsolidado_2(CECIP_SeguimientoMetasConsolidado_2_DTO item);
        Task<List<CECIP_Avance_Leer_Response_DTO>> CECIP_Avance_Leer(CECIP_Avance_Leer_DTO item);
        Task<List<CECIP_EstatusHistorial_Leer_Response_DTO>> CECIP_EstatusHistorial_Leer(CECIP_EstatusHistorial_Leer_DTO item);
        Task<List<CECIP_Observacion_Editar_Response_DTO>> CECIP_Observacion_Editar(CECIP_Observacion_Editar_DTO item);
        Task<List<CECIP_Dashboard_Leer_Response_DTO>> CECIP_Dashboard_Leer();
        Task<bool> CECIP_MetaSeguimiento_LeerConsolidado(CECIP_MetaSeguimiento_LeerConsolidado_DTO item);
        Task<bool> CECIP_ProyectoRespuesta_Leer(CECIP_ProyectoRespuesta_Leer_DTO item);
        Task<List<CECIP_ProyectoEstatus_ValidarMasivo_Response_DTO>> CECIP_ProyectoEstatus_ValidarMasivo();
        Task<List<CECIP_Fase_Eliminar_Response_DTO>> CECIP_Fase_Eliminar(CECIP_Fase_Eliminar_DTO item);
        Task<List<CECIP_Pregunta_Auditoria_Response_DTO>> CECIP_Pregunta_Auditoria();
        Task<bool> CECIP_Modelo_Leer(CECIP_Modelo_Leer_DTO item);
        Task<List<CECIP_Imagen_Eliminar_Response_DTO>> CECIP_Imagen_Eliminar(CECIP_Imagen_Eliminar_DTO item);
        Task<List<CECIP_Descarte_LeerPorProyecto_Response_DTO>> CECIP_Descarte_LeerPorProyecto(CECIP_Descarte_LeerPorProyecto_DTO item);
        Task<bool> CECIP_Proyecto_Actualizar(CECIP_Proyecto_Actualizar_DTO item);
        Task<List<CECIP_Imagen_Leer_Response_DTO>> CECIP_Imagen_Leer(CECIP_Imagen_Leer_DTO item);
        Task<List<CECIP_Reporte_LeerRespuestas_Response_DTO>> CECIP_Reporte_LeerRespuestas(CECIP_Reporte_LeerRespuestas_DTO item);
        Task<bool> CECIP_Meta_UpsertPorEntidad(CECIP_Meta_UpsertPorEntidad_DTO item);
        Task<List<CECIP_PreguntaReserva_LeerPorSeccion3_Response_DTO>> CECIP_PreguntaReserva_LeerPorSeccion3();
        Task<List<CECIP_Imagen_Reactivar_Response_DTO>> CECIP_Imagen_Reactivar(CECIP_Imagen_Reactivar_DTO item);
        Task<bool> CECIP_Reporte_LeerAvance(CECIP_Reporte_LeerAvance_DTO item);
        Task<List<CECIP_AvanceSeccion_Leer_Response_DTO>> CECIP_AvanceSeccion_Leer(CECIP_AvanceSeccion_Leer_DTO item);
        Task<bool> CECIP_ProyectoSeccionAvance_Leer(CECIP_ProyectoSeccionAvance_Leer_DTO item);
        Task<bool> CECIP_ProyectoSeccionAvance_Actualizar(CECIP_ProyectoSeccionAvance_Actualizar_DTO item);
        Task<bool> CECIP_Proyecto_Eliminar(CECIP_Proyecto_Eliminar_DTO item);
        Task<bool> CECIP_Fase_Crear(CECIP_Fase_Crear_DTO item);
        Task<List<CECIP_INEGI_EntidadFederativa_Leer_Response_DTO>> CECIP_INEGI_EntidadFederativa_Leer();
        Task<List<CECIP_Reactivo_Leer_Response_DTO>> CECIP_Reactivo_Leer(CECIP_Reactivo_Leer_DTO item);
        Task<bool> CECIP_Estatus_CalcularDinamico(CECIP_Estatus_CalcularDinamico_DTO item);
        Task<List<CECIP_Fase_Leer_Response_DTO>> CECIP_Fase_Leer(CECIP_Fase_Leer_DTO item);
        Task<List<CECIP_Meta_Leer_Response_DTO>> CECIP_Meta_Leer();
        Task<List<CECIP_ProyectoFase_Leer_Response_DTO>> CECIP_ProyectoFase_Leer(CECIP_ProyectoFase_Leer_DTO item);
        Task<List<CECIP_Proyecto_Crear_Response_DTO>> CECIP_Proyecto_Crear(CECIP_Proyecto_Crear_DTO item);
        Task<List<CECIP_Respuesta_Leer_Response_DTO>> CECIP_Respuesta_Leer(CECIP_Respuesta_Leer_DTO item);
        Task<List<CECIP_Observacion_Leer_Response_DTO>> CECIP_Observacion_Leer(CECIP_Observacion_Leer_DTO item);
        Task<List<CECIP_Reporte_LeerCompleto_Response_DTO>> CECIP_Reporte_LeerCompleto(CECIP_Reporte_LeerCompleto_DTO item);
        Task<bool> CECIP_Imagen_Crear(CECIP_Imagen_Crear_DTO item);
        Task<List<CECIP_Proyecto_LeerParaMapa_Response_DTO>> CECIP_Proyecto_LeerParaMapa(CECIP_Proyecto_LeerParaMapa_DTO item);
        Task<List<CECIP_INEGI_Municipio_Leer_Response_DTO>> CECIP_INEGI_Municipio_Leer(CECIP_INEGI_Municipio_Leer_DTO item);
        Task<bool> CECIP_ProyectoRespuesta_Actualizar(CECIP_ProyectoRespuesta_Actualizar_DTO item);
        Task<List<CECIP_Descarte_Insertar_Response_DTO>> CECIP_Descarte_Insertar(CECIP_Descarte_Insertar_DTO item);
        Task<List<CECIP_PreguntaDonante_LeerPorSeccion3_Response_DTO>> CECIP_PreguntaDonante_LeerPorSeccion3();
        Task<bool> CECIP_Proyecto_Leer(CECIP_Proyecto_Leer_DTO item);
        Task<List<CECIP_EstatusFaseRel_Leer_Response_DTO>> CECIP_EstatusFaseRel_Leer(CECIP_EstatusFaseRel_Leer_DTO item);
        Task<List<CECIP_Observacion_Crear_Response_DTO>> CECIP_Observacion_Crear(CECIP_Observacion_Crear_DTO item);
    }
}
