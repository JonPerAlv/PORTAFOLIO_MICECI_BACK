using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface ISIRERepository
    {
        Task<bool> SIRE_RegistroFirma_Actualizar(SIRE_RegistroFirma_Actualizar_DTO item);
        Task<bool> SIRE_CorreosNotificacion_Eliminar(SIRE_CorreosNotificacion_Eliminar_DTO item);
        Task<bool> SIRE_RegistroFirmaEliminados_Crear(SIRE_RegistroFirmaEliminados_Crear_DTO item);
        Task<bool> SIRE_RegistroGeneral_Crear(SIRE_RegistroGeneral_Crear_DTO item);
        Task<bool> SIRE_RegistroEliminado_Eliminar(SIRE_RegistroEliminado_Eliminar_DTO item);
        Task<List<SIRE_RegistroFirmaEliminados_Leer_Response_DTO>> SIRE_RegistroFirmaEliminados_Leer(SIRE_RegistroFirmaEliminados_Leer_DTO item);
        Task<List<SIRE_RegistroFirma_Eliminar_Response_DTO>> SIRE_RegistroFirma_Eliminar(SIRE_RegistroFirma_Eliminar_DTO item);
        Task<List<SIRE_Observaciones_Eliminar_Response_DTO>> SIRE_Observaciones_Eliminar(SIRE_Observaciones_Eliminar_DTO item);
        Task<List<SIRE_CorreosNotificacion_Crear_Response_DTO>> SIRE_CorreosNotificacion_Crear(SIRE_CorreosNotificacion_Crear_DTO item);
        Task<List<SIRE_sp_GetEstadisticasByDelegacion_Response_DTO>> SIRE_sp_GetEstadisticasByDelegacion(SIRE_sp_GetEstadisticasByDelegacion_DTO item);
        Task<List<SIRE_RegistroFirma_Crear_Response_DTO>> SIRE_RegistroFirma_Crear(SIRE_RegistroFirma_Crear_DTO item);
        Task<List<SIRE_RegistroFirmaOOAD_Leer_Response_DTO>> SIRE_RegistroFirmaOOAD_Leer(SIRE_RegistroFirmaOOAD_Leer_DTO item);
        Task<List<SIRE_RegistroFirmaOOAD_Eliminar_Response_DTO>> SIRE_RegistroFirmaOOAD_Eliminar(SIRE_RegistroFirmaOOAD_Eliminar_DTO item);
        Task<List<SIRE_RegistroFirmaOOAD_Crear_Response_DTO>> SIRE_RegistroFirmaOOAD_Crear(SIRE_RegistroFirmaOOAD_Crear_DTO item);
        Task<List<SIRE_RegistroFirma_Leer_Response_DTO>> SIRE_RegistroFirma_Leer(SIRE_RegistroFirma_Leer_DTO item);
        Task<List<SIRE_RegistroEliminado_Crear_Response_DTO>> SIRE_RegistroEliminado_Crear(SIRE_RegistroEliminado_Crear_DTO item);
        Task<List<SIRE_RegistroEliminado_Leer_Response_DTO>> SIRE_RegistroEliminado_Leer(SIRE_RegistroEliminado_Leer_DTO item);
        Task<List<SIRE_RegistroGeneral_Eliminar_Response_DTO>> SIRE_RegistroGeneral_Eliminar(SIRE_RegistroGeneral_Eliminar_DTO item);
        Task<List<SIRE_Observaciones_Leer_Response_DTO>> SIRE_Observaciones_Leer(SIRE_Observaciones_Leer_DTO item);
        Task<List<SIRE_CorreosNotificacion_Leer_Response_DTO>> SIRE_CorreosNotificacion_Leer(SIRE_CorreosNotificacion_Leer_DTO item);
        Task<List<SIRE_sp_GetRegistrosCompletosByUnidad_Response_DTO>> SIRE_sp_GetRegistrosCompletosByUnidad(SIRE_sp_GetRegistrosCompletosByUnidad_DTO item);
        Task<List<SIRE_RegistroGeneral_Actualizar_Response_DTO>> SIRE_RegistroGeneral_Actualizar(SIRE_RegistroGeneral_Actualizar_DTO item);
        Task<List<SIRE_RegistroGeneral_Leer_Response_DTO>> SIRE_RegistroGeneral_Leer(SIRE_RegistroGeneral_Leer_DTO item);
        Task<List<SIRE_Registro_Eliminar_Response_DTO>> SIRE_Registro_Eliminar(SIRE_Registro_Eliminar_DTO item);
        Task<List<SIRE_Registro_Actualizar_Response_DTO>> SIRE_Registro_Actualizar(SIRE_Registro_Actualizar_DTO item);
        Task<List<SIRE_RegistroFirmaOOAD_Actualizar_Response_DTO>> SIRE_RegistroFirmaOOAD_Actualizar(SIRE_RegistroFirmaOOAD_Actualizar_DTO item);
        Task<List<SIRE_Registro_Crear_Response_DTO>> SIRE_Registro_Crear(SIRE_Registro_Crear_DTO item);
        Task<List<SIRE_sp_GetRegistroDetalle_Response_DTO>> SIRE_sp_GetRegistroDetalle(SIRE_sp_GetRegistroDetalle_DTO item);
        Task<List<SIRE_Observaciones_Actualizar_Response_DTO>> SIRE_Observaciones_Actualizar(SIRE_Observaciones_Actualizar_DTO item);
        Task<List<SIRE_RegistroFirmaEliminados_Eliminar_Response_DTO>> SIRE_RegistroFirmaEliminados_Eliminar(SIRE_RegistroFirmaEliminados_Eliminar_DTO item);
        Task<List<SIRE_Observaciones_Crear_Response_DTO>> SIRE_Observaciones_Crear(SIRE_Observaciones_Crear_DTO item);
        Task<List<SIRE_Registro_Leer_Response_DTO>> SIRE_Registro_Leer(SIRE_Registro_Leer_DTO item);
        Task<List<SIRE_CorreosNotificacion_Actualizar_Response_DTO>> SIRE_CorreosNotificacion_Actualizar(SIRE_CorreosNotificacion_Actualizar_DTO item);
        Task<List<SIRE_sp_GetRiesgosSupervision_Response_DTO>> SIRE_sp_GetRiesgosSupervision(SIRE_sp_GetRiesgosSupervision_DTO item);
        Task<List<SIRE_sp_GetRiesgosCercanos_Response_DTO>> SIRE_sp_GetRiesgosCercanos(SIRE_sp_GetRiesgosCercanos_DTO item);
        Task<List<SIRE_Dashboard_Response_DTO>> SIRE_GetDashboardCumplimiento(string cCveDelegacion);
    }
}
