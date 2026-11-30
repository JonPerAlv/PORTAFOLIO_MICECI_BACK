using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class CECIPService : ICECIPService
    {
        private readonly ICECIPRepository _repo;

        public CECIPService(ICECIPRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CECIP_Observacion_Eliminar_Response_DTO>> CECIP_Observacion_Eliminar(CECIP_Observacion_Eliminar_DTO item)
        {
            return await _repo.CECIP_Observacion_Eliminar(item);
        }

        public async Task<List<CECIP_EstatusHistorial_Crear_Response_DTO>> CECIP_EstatusHistorial_Crear(CECIP_EstatusHistorial_Crear_DTO item)
        {
            return await _repo.CECIP_EstatusHistorial_Crear(item);
        }

        public async Task<List<CECIP_Fase_Editar_Response_DTO>> CECIP_Fase_Editar(CECIP_Fase_Editar_DTO item)
        {
            return await _repo.CECIP_Fase_Editar(item);
        }

        public async Task<List<CECIP_ProyectoAvance_LeerResumen_Response_DTO>> CECIP_ProyectoAvance_LeerResumen(CECIP_ProyectoAvance_LeerResumen_DTO item)
        {
            return await _repo.CECIP_ProyectoAvance_LeerResumen(item);
        }

        public async Task<List<CECIP_INEGI_Localidad_Leer_Response_DTO>> CECIP_INEGI_Localidad_Leer(CECIP_INEGI_Localidad_Leer_DTO item)
        {
            return await _repo.CECIP_INEGI_Localidad_Leer(item);
        }

        public async Task<List<CECIP_PreguntaTipoDonante_Leer_Response_DTO>> CECIP_PreguntaTipoDonante_Leer(CECIP_PreguntaTipoDonante_Leer_DTO item)
        {
            return await _repo.CECIP_PreguntaTipoDonante_Leer(item);
        }

        public async Task<List<CECIP_SeguimientoMetasConsolidado_2_Response_DTO>> CECIP_SeguimientoMetasConsolidado_2(CECIP_SeguimientoMetasConsolidado_2_DTO item)
        {
            return await _repo.CECIP_SeguimientoMetasConsolidado_2(item);
        }

        public async Task<List<CECIP_Avance_Leer_Response_DTO>> CECIP_Avance_Leer(CECIP_Avance_Leer_DTO item)
        {
            return await _repo.CECIP_Avance_Leer(item);
        }

        public async Task<List<CECIP_EstatusHistorial_Leer_Response_DTO>> CECIP_EstatusHistorial_Leer(CECIP_EstatusHistorial_Leer_DTO item)
        {
            return await _repo.CECIP_EstatusHistorial_Leer(item);
        }

        public async Task<List<CECIP_Observacion_Editar_Response_DTO>> CECIP_Observacion_Editar(CECIP_Observacion_Editar_DTO item)
        {
            return await _repo.CECIP_Observacion_Editar(item);
        }

        public async Task<List<CECIP_Dashboard_Leer_Response_DTO>> CECIP_Dashboard_Leer()
        {
            return await _repo.CECIP_Dashboard_Leer();
        }

        public async Task<bool> CECIP_MetaSeguimiento_LeerConsolidado(CECIP_MetaSeguimiento_LeerConsolidado_DTO item)
        {
            return await _repo.CECIP_MetaSeguimiento_LeerConsolidado(item);
        }

        public async Task<bool> CECIP_ProyectoRespuesta_Leer(CECIP_ProyectoRespuesta_Leer_DTO item)
        {
            return await _repo.CECIP_ProyectoRespuesta_Leer(item);
        }

        public async Task<List<CECIP_ProyectoEstatus_ValidarMasivo_Response_DTO>> CECIP_ProyectoEstatus_ValidarMasivo()
        {
            return await _repo.CECIP_ProyectoEstatus_ValidarMasivo();
        }

        public async Task<List<CECIP_Fase_Eliminar_Response_DTO>> CECIP_Fase_Eliminar(CECIP_Fase_Eliminar_DTO item)
        {
            return await _repo.CECIP_Fase_Eliminar(item);
        }

        public async Task<List<CECIP_Pregunta_Auditoria_Response_DTO>> CECIP_Pregunta_Auditoria()
        {
            return await _repo.CECIP_Pregunta_Auditoria();
        }

        public async Task<bool> CECIP_Modelo_Leer(CECIP_Modelo_Leer_DTO item)
        {
            return await _repo.CECIP_Modelo_Leer(item);
        }

        public async Task<List<CECIP_Imagen_Eliminar_Response_DTO>> CECIP_Imagen_Eliminar(CECIP_Imagen_Eliminar_DTO item)
        {
            return await _repo.CECIP_Imagen_Eliminar(item);
        }

        public async Task<List<CECIP_Descarte_LeerPorProyecto_Response_DTO>> CECIP_Descarte_LeerPorProyecto(CECIP_Descarte_LeerPorProyecto_DTO item)
        {
            return await _repo.CECIP_Descarte_LeerPorProyecto(item);
        }

        public async Task<bool> CECIP_Proyecto_Actualizar(CECIP_Proyecto_Actualizar_DTO item)
        {
            return await _repo.CECIP_Proyecto_Actualizar(item);
        }

        public async Task<List<CECIP_Imagen_Leer_Response_DTO>> CECIP_Imagen_Leer(CECIP_Imagen_Leer_DTO item)
        {
            return await _repo.CECIP_Imagen_Leer(item);
        }

        public async Task<List<CECIP_Reporte_LeerRespuestas_Response_DTO>> CECIP_Reporte_LeerRespuestas(CECIP_Reporte_LeerRespuestas_DTO item)
        {
            return await _repo.CECIP_Reporte_LeerRespuestas(item);
        }

        public async Task<bool> CECIP_Meta_UpsertPorEntidad(CECIP_Meta_UpsertPorEntidad_DTO item)
        {
            return await _repo.CECIP_Meta_UpsertPorEntidad(item);
        }

        public async Task<List<CECIP_PreguntaReserva_LeerPorSeccion3_Response_DTO>> CECIP_PreguntaReserva_LeerPorSeccion3()
        {
            return await _repo.CECIP_PreguntaReserva_LeerPorSeccion3();
        }

        public async Task<List<CECIP_Imagen_Reactivar_Response_DTO>> CECIP_Imagen_Reactivar(CECIP_Imagen_Reactivar_DTO item)
        {
            return await _repo.CECIP_Imagen_Reactivar(item);
        }

        public async Task<bool> CECIP_Reporte_LeerAvance(CECIP_Reporte_LeerAvance_DTO item)
        {
            return await _repo.CECIP_Reporte_LeerAvance(item);
        }

        public async Task<List<CECIP_AvanceSeccion_Leer_Response_DTO>> CECIP_AvanceSeccion_Leer(CECIP_AvanceSeccion_Leer_DTO item)
        {
            return await _repo.CECIP_AvanceSeccion_Leer(item);
        }

        public async Task<bool> CECIP_ProyectoSeccionAvance_Leer(CECIP_ProyectoSeccionAvance_Leer_DTO item)
        {
            return await _repo.CECIP_ProyectoSeccionAvance_Leer(item);
        }

        public async Task<bool> CECIP_ProyectoSeccionAvance_Actualizar(CECIP_ProyectoSeccionAvance_Actualizar_DTO item)
        {
            return await _repo.CECIP_ProyectoSeccionAvance_Actualizar(item);
        }

        public async Task<bool> CECIP_Proyecto_Eliminar(CECIP_Proyecto_Eliminar_DTO item)
        {
            return await _repo.CECIP_Proyecto_Eliminar(item);
        }

        public async Task<bool> CECIP_Fase_Crear(CECIP_Fase_Crear_DTO item)
        {
            return await _repo.CECIP_Fase_Crear(item);
        }

        public async Task<List<CECIP_INEGI_EntidadFederativa_Leer_Response_DTO>> CECIP_INEGI_EntidadFederativa_Leer()
        {
            return await _repo.CECIP_INEGI_EntidadFederativa_Leer();
        }

        public async Task<List<CECIP_Reactivo_Leer_Response_DTO>> CECIP_Reactivo_Leer(CECIP_Reactivo_Leer_DTO item)
        {
            return await _repo.CECIP_Reactivo_Leer(item);
        }

        public async Task<bool> CECIP_Estatus_CalcularDinamico(CECIP_Estatus_CalcularDinamico_DTO item)
        {
            return await _repo.CECIP_Estatus_CalcularDinamico(item);
        }

        public async Task<List<CECIP_Fase_Leer_Response_DTO>> CECIP_Fase_Leer(CECIP_Fase_Leer_DTO item)
        {
            return await _repo.CECIP_Fase_Leer(item);
        }

        public async Task<List<CECIP_Meta_Leer_Response_DTO>> CECIP_Meta_Leer()
        {
            return await _repo.CECIP_Meta_Leer();
        }

        public async Task<List<CECIP_ProyectoFase_Leer_Response_DTO>> CECIP_ProyectoFase_Leer(CECIP_ProyectoFase_Leer_DTO item)
        {
            return await _repo.CECIP_ProyectoFase_Leer(item);
        }

        public async Task<List<CECIP_Proyecto_Crear_Response_DTO>> CECIP_Proyecto_Crear(CECIP_Proyecto_Crear_DTO item)
        {
            return await _repo.CECIP_Proyecto_Crear(item);
        }

        public async Task<List<CECIP_Respuesta_Leer_Response_DTO>> CECIP_Respuesta_Leer(CECIP_Respuesta_Leer_DTO item)
        {
            return await _repo.CECIP_Respuesta_Leer(item);
        }

        public async Task<List<CECIP_Observacion_Leer_Response_DTO>> CECIP_Observacion_Leer(CECIP_Observacion_Leer_DTO item)
        {
            return await _repo.CECIP_Observacion_Leer(item);
        }

        public async Task<List<CECIP_Reporte_LeerCompleto_Response_DTO>> CECIP_Reporte_LeerCompleto(CECIP_Reporte_LeerCompleto_DTO item)
        {
            return await _repo.CECIP_Reporte_LeerCompleto(item);
        }

        public async Task<bool> CECIP_Imagen_Crear(CECIP_Imagen_Crear_DTO item)
        {
            return await _repo.CECIP_Imagen_Crear(item);
        }

        public async Task<List<CECIP_Proyecto_LeerParaMapa_Response_DTO>> CECIP_Proyecto_LeerParaMapa(CECIP_Proyecto_LeerParaMapa_DTO item)
        {
            return await _repo.CECIP_Proyecto_LeerParaMapa(item);
        }

        public async Task<List<CECIP_INEGI_Municipio_Leer_Response_DTO>> CECIP_INEGI_Municipio_Leer(CECIP_INEGI_Municipio_Leer_DTO item)
        {
            return await _repo.CECIP_INEGI_Municipio_Leer(item);
        }

        public async Task<bool> CECIP_ProyectoRespuesta_Actualizar(CECIP_ProyectoRespuesta_Actualizar_DTO item)
        {
            return await _repo.CECIP_ProyectoRespuesta_Actualizar(item);
        }

        public async Task<List<CECIP_Descarte_Insertar_Response_DTO>> CECIP_Descarte_Insertar(CECIP_Descarte_Insertar_DTO item)
        {
            return await _repo.CECIP_Descarte_Insertar(item);
        }

        public async Task<List<CECIP_PreguntaDonante_LeerPorSeccion3_Response_DTO>> CECIP_PreguntaDonante_LeerPorSeccion3()
        {
            return await _repo.CECIP_PreguntaDonante_LeerPorSeccion3();
        }

        public async Task<bool> CECIP_Proyecto_Leer(CECIP_Proyecto_Leer_DTO item)
        {
            return await _repo.CECIP_Proyecto_Leer(item);
        }

        public async Task<List<CECIP_EstatusFaseRel_Leer_Response_DTO>> CECIP_EstatusFaseRel_Leer(CECIP_EstatusFaseRel_Leer_DTO item)
        {
            return await _repo.CECIP_EstatusFaseRel_Leer(item);
        }

        public async Task<List<CECIP_Observacion_Crear_Response_DTO>> CECIP_Observacion_Crear(CECIP_Observacion_Crear_DTO item)
        {
            return await _repo.CECIP_Observacion_Crear(item);
        }

    }
}
