using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class RAUService : IRAUService
    {
        private readonly IRAURepository _repo;

        public RAUService(IRAURepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes(RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes(item);
        }

        public async Task<List<RAU_RegistroEvento_Notificacion_Response_DTO>> RAU_RegistroEvento_Notificacion(RAU_RegistroEvento_Notificacion_DTO item)
        {
            return await _repo.RAU_RegistroEvento_Notificacion(item);
        }

        public async Task<bool> RAU_EditarEvento_Notificacion(RAU_EditarEvento_Notificacion_DTO item)
        {
            return await _repo.RAU_EditarEvento_Notificacion(item);
        }

        public async Task<bool> RAU_ActualizarEstatus_Notificacion(RAU_ActualizarEstatus_Notificacion_DTO item)
        {
            return await _repo.RAU_ActualizarEstatus_Notificacion(item);
        }

        public async Task<List<RAU_sp_GetEventosByUnidad_Response_DTO>> RAU_sp_GetEventosByUnidad(RAU_sp_GetEventosByUnidad_DTO item)
        {
            return await _repo.RAU_sp_GetEventosByUnidad(item);
        }

        public async Task<List<RAU_sp_GetAllSignosSintomas_Response_DTO>> RAU_sp_GetAllSignosSintomas(RAU_sp_GetAllSignosSintomas_DTO item)
        {
            return await _repo.RAU_sp_GetAllSignosSintomas(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteCierre_Response_DTO>> RAU_RegistroEvento_ReporteCierre(RAU_RegistroEvento_ReporteCierre_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteCierre(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaComplicacion(RAU_EliminarEvento_ReporteAtnMedicaComplicacion_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAtnMedicaComplicacion(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaIndicaciones(RAU_EliminarEvento_ReporteAtnMedicaIndicaciones_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAtnMedicaIndicaciones(item);
        }

        public async Task<List<RAU_sp_GetAllSitiosAnatomicos_Response_DTO>> RAU_sp_GetAllSitiosAnatomicos(RAU_sp_GetAllSitiosAnatomicos_DTO item)
        {
            return await _repo.RAU_sp_GetAllSitiosAnatomicos(item);
        }

        public async Task<List<RAU_sp_GetAllSecciones_Response_DTO>> RAU_sp_GetAllSecciones(RAU_sp_GetAllSecciones_DTO item)
        {
            return await _repo.RAU_sp_GetAllSecciones(item);
        }

        public async Task<List<RAU_sp_GetAllProfesionalesSaludIndico_Response_DTO>> RAU_sp_GetAllProfesionalesSaludIndico(RAU_sp_GetAllProfesionalesSaludIndico_DTO item)
        {
            return await _repo.RAU_sp_GetAllProfesionalesSaludIndico(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSospMaltratoTipoLesion(RAU_EliminarEvento_ReporteSospMaltratoTipoLesion_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteSospMaltratoTipoLesion(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedicaProfSalud_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedicaProfSalud(RAU_RegistroEvento_ReporteAtnMedicaProfSalud_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAtnMedicaProfSalud(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccSitAnatLes_Response_DTO>> RAU_RegistroEvento_ReporteAccSitAnatLes(RAU_RegistroEvento_ReporteAccSitAnatLes_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAccSitAnatLes(item);
        }

        public async Task<bool> RAU_EliminarEvento_Cierre(RAU_EliminarEvento_Cierre_DTO item)
        {
            return await _repo.RAU_EliminarEvento_Cierre(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteCierreComplicacion(RAU_EliminarEvento_ReporteCierreComplicacion_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteCierreComplicacion(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccConsecuencia(RAU_EliminarEvento_ReporteAccConsecuencia_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAccConsecuencia(item);
        }

        public async Task<List<RAU_sp_GetAllTiposLesion_Response_DTO>> RAU_sp_GetAllTiposLesion(RAU_sp_GetAllTiposLesion_DTO item)
        {
            return await _repo.RAU_sp_GetAllTiposLesion(item);
        }

        public async Task<bool> RAU_RegistroEvento_Firma(RAU_RegistroEvento_Firma_DTO item)
        {
            return await _repo.RAU_RegistroEvento_Firma(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSignosSintomas(RAU_EliminarEvento_ReporteSignosSintomas_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteSignosSintomas(item);
        }

        public async Task<List<RAU_sp_GetAllTiposObservador_Response_DTO>> RAU_sp_GetAllTiposObservador(RAU_sp_GetAllTiposObservador_DTO item)
        {
            return await _repo.RAU_sp_GetAllTiposObservador(item);
        }

        public async Task<bool> RAU_EliminarDatosClasificacion(RAU_EliminarDatosClasificacion_DTO item)
        {
            return await _repo.RAU_EliminarDatosClasificacion(item);
        }

        public async Task<bool> RAU_EliminarEventosClasificacion(RAU_EliminarEventosClasificacion_DTO item)
        {
            return await _repo.RAU_EliminarEventosClasificacion(item);
        }

        public async Task<bool> RAU_ReporteActualizado(RAU_ReporteActualizado_DTO item)
        {
            return await _repo.RAU_ReporteActualizado(item);
        }

        public async Task<bool> RAU_VerificarAlarmas(RAU_VerificarAlarmas_DTO item)
        {
            return await _repo.RAU_VerificarAlarmas(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedicaIndicaciones(RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAtnMedicaIndicaciones(item);
        }

        public async Task<List<RAU_sp_GetAllAgentes_Response_DTO>> RAU_sp_GetAllAgentes(RAU_sp_GetAllAgentes_DTO item)
        {
            return await _repo.RAU_sp_GetAllAgentes(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteSeguimientos_Response_DTO>> RAU_RegistroEvento_ReporteSeguimientos(RAU_RegistroEvento_ReporteSeguimientos_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteSeguimientos(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaSecSalud(RAU_EliminarEvento_ReporteAtnMedicaSecSalud_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAtnMedicaSecSalud(item);
        }

        public async Task<bool> RAU_EliminarEvento_Detalles(RAU_EliminarEvento_Detalles_DTO item)
        {
            return await _repo.RAU_EliminarEvento_Detalles(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccAgente_Response_DTO>> RAU_RegistroEvento_ReporteAccAgente(RAU_RegistroEvento_ReporteAccAgente_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAccAgente(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccSitAnatLes(RAU_EliminarEvento_ReporteAccSitAnatLes_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAccSitAnatLes(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteSospMaltratoAgresor_Response_DTO>> RAU_RegistroEvento_ReporteSospMaltratoAgresor(RAU_RegistroEvento_ReporteSospMaltratoAgresor_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteSospMaltratoAgresor(item);
        }

        public async Task<List<RAU_sp_GetAllCampos_Response_DTO>> RAU_sp_GetAllCampos(RAU_sp_GetAllCampos_DTO item)
        {
            return await _repo.RAU_sp_GetAllCampos(item);
        }

        public async Task<List<RAU_sp_GetEstadisticasEventos_Response_DTO>> RAU_sp_GetEstadisticasEventos()
        {
            return await _repo.RAU_sp_GetEstadisticasEventos();
        }

        public async Task<List<RAU_RegistroEvento_ReporteCierreComplicacion_Response_DTO>> RAU_RegistroEvento_ReporteCierreComplicacion(RAU_RegistroEvento_ReporteCierreComplicacion_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteCierreComplicacion(item);
        }

        public async Task<List<RAU_sp_GetAllLugaresEvento_Response_DTO>> RAU_sp_GetAllLugaresEvento(RAU_sp_GetAllLugaresEvento_DTO item)
        {
            return await _repo.RAU_sp_GetAllLugaresEvento(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccConsecuencia_Response_DTO>> RAU_RegistroEvento_ReporteAccConsecuencia(RAU_RegistroEvento_ReporteAccConsecuencia_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAccConsecuencia(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteSignosSintomas_Response_DTO>> RAU_RegistroEvento_ReporteSignosSintomas(RAU_RegistroEvento_ReporteSignosSintomas_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteSignosSintomas(item);
        }

        public async Task<List<RAU_sp_GetAllComplicaciones_Response_DTO>> RAU_sp_GetAllComplicaciones(RAU_sp_GetAllComplicaciones_DTO item)
        {
            return await _repo.RAU_sp_GetAllComplicaciones(item);
        }

        public async Task<List<RAU_sp_GetEventosByDelegacion_Response_DTO>> RAU_sp_GetEventosByDelegacion(RAU_sp_GetEventosByDelegacion_DTO item)
        {
            return await _repo.RAU_sp_GetEventosByDelegacion(item);
        }

        public async Task<List<RAU_RegistroEvento_Observaciones_Response_DTO>> RAU_RegistroEvento_Observaciones(RAU_RegistroEvento_Observaciones_DTO item)
        {
            return await _repo.RAU_RegistroEvento_Observaciones(item);
        }

        public async Task<List<RAU_sp_GetAllSectoresSalud_Response_DTO>> RAU_sp_GetAllSectoresSalud(RAU_sp_GetAllSectoresSalud_DTO item)
        {
            return await _repo.RAU_sp_GetAllSectoresSalud(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccComoOcurrio(RAU_EliminarEvento_ReporteAccComoOcurrio_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAccComoOcurrio(item);
        }

        public async Task<List<RAU_AlarmasOOADDTO>> RAU_LeerAlarmaOOAD(RAU_LeerAlarmaOOAD_DTO item)
        {
            return await _repo.RAU_LeerAlarmaOOAD(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedica_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedica(RAU_RegistroEvento_ReporteAtnMedica_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAtnMedica(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaSeguimientos(RAU_EliminarEvento_ReporteAtnMedicaSeguimientos_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAtnMedicaSeguimientos(item);
        }

        public async Task<List<RAU_sp_GetAllFormasOcurrio_Response_DTO>> RAU_sp_GetAllFormasOcurrio(RAU_sp_GetAllFormasOcurrio_DTO item)
        {
            return await _repo.RAU_sp_GetAllFormasOcurrio(item);
        }

        public async Task<List<RAU_sp_GetAllActividades_Response_DTO>> RAU_sp_GetAllActividades(RAU_sp_GetAllActividades_DTO item)
        {
            return await _repo.RAU_sp_GetAllActividades(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_Response_DTO>> RAU_RegistroEvento_ReporteSospMaltratoTipoLesion(RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteSospMaltratoTipoLesion(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSeguimientoUNO(RAU_EliminarEvento_ReporteSeguimientoUNO_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteSeguimientoUNO(item);
        }

        public async Task<List<RAU_sp_GetAllConsecuencias_Response_DTO>> RAU_sp_GetAllConsecuencias(RAU_sp_GetAllConsecuencias_DTO item)
        {
            return await _repo.RAU_sp_GetAllConsecuencias(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteSospMaltrato_Response_DTO>> RAU_RegistroEvento_ReporteSospMaltrato(RAU_RegistroEvento_ReporteSospMaltrato_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteSospMaltrato(item);
        }

        public async Task<List<RAU_sp_GetAllEstatus_Response_DTO>> RAU_sp_GetAllEstatus(RAU_sp_GetAllEstatus_DTO item)
        {
            return await _repo.RAU_sp_GetAllEstatus(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccAgente(RAU_EliminarEvento_ReporteAccAgente_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAccAgente(item);
        }

        public async Task<List<RAU_sp_GetAllClasificaciones_Response_DTO>> RAU_sp_GetAllClasificaciones(RAU_sp_GetAllClasificaciones_DTO item)
        {
            return await _repo.RAU_sp_GetAllClasificaciones(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSospMaltratoAgresor(RAU_EliminarEvento_ReporteSospMaltratoAgresor_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteSospMaltratoAgresor(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccComoOcurrio_Response_DTO>> RAU_RegistroEvento_ReporteAccComoOcurrio(RAU_RegistroEvento_ReporteAccComoOcurrio_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAccComoOcurrio(item);
        }

        public async Task<List<RAU_sp_GetAllProfesionalesSalud_Response_DTO>> RAU_sp_GetAllProfesionalesSalud(RAU_sp_GetAllProfesionalesSalud_DTO item)
        {
            return await _repo.RAU_sp_GetAllProfesionalesSalud(item);
        }

        public async Task<bool> RAU_AlarmasOOAD_Verificacion(RAU_AlarmasOOAD_Verificacion_DTO item)
        {
            return await _repo.RAU_AlarmasOOAD_Verificacion(item);
        }

        public async Task<List<RAU_sp_GetNotificacionDetalle_Response_DTO>> RAU_sp_GetNotificacionDetalle(RAU_sp_GetNotificacionDetalle_DTO item)
        {
            return await _repo.RAU_sp_GetNotificacionDetalle(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedica(RAU_EliminarEvento_ReporteAtnMedica_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAtnMedica(item);
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedicaSecSalud_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedicaSecSalud(RAU_RegistroEvento_ReporteAtnMedicaSecSalud_DTO item)
        {
            return await _repo.RAU_RegistroEvento_ReporteAtnMedicaSecSalud(item);
        }

        public async Task<List<RAU_sp_GetAllAgresores_Response_DTO>> RAU_sp_GetAllAgresores(RAU_sp_GetAllAgresores_DTO item)
        {
            return await _repo.RAU_sp_GetAllAgresores(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes(RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes(item);
        }

        public async Task<RAU_AlarmasGuard_Verificacion_Response_DTO> RAU_AlarmasGuard_Verificacion(RAU_AlarmasGuard_Verificacion_DTO item)
        {
            return await _repo.RAU_AlarmasGuard_Verificacion(item);
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaProfSalud(RAU_EliminarEvento_ReporteAtnMedicaProfSalud_DTO item)
        {
            return await _repo.RAU_EliminarEvento_ReporteAtnMedicaProfSalud(item);
        }

        public async Task<List<RAU_sp_GetAllNivelesAtencion_Response_DTO>> RAU_sp_GetAllNivelesAtencion(RAU_sp_GetAllNivelesAtencion_DTO item)
        {
            return await _repo.RAU_sp_GetAllNivelesAtencion(item);
        }

        public async Task<List<VW_RAU_ObservacionesDTO>> RAU_sp_GetAllObservaciones(VW_RAU_ObservacionesDTO item)
        {
            return await _repo.RAU_sp_GetAllObservaciones(item);
        }

        public async Task<List<RAU_LeerLista_ReporteACCAgente_ResponseDTO>> RAU_LeerLista_ReporteACCAgente(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteACCAgente(item);
        }

        public async Task<List<RAU_LeerLista_ReporteACCComoOcurrio_ResponseDTO>> RAU_LeerLista_ReporteACCComoOcurrio(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteACCComoOcurrio(item);
        }

        public async Task<List<RAU_LeerLista_ReporteACCConsecuencia_ResponseDTO>> RAU_LeerLista_ReporteACCConsecuencia(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteACCConsecuencia(item);
        }

        public async Task<List<RAU_LeerLista_ReporteACCSitAnatLes_ResponseDTO>> RAU_LeerLista_ReporteACCSitAnatLes(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteACCSitAnatLes(item);
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedicaIndicaciones_ResponseDTO>> RAU_LeerLista_ReporteAtnMedicaIndicaciones(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteAtnMedicaIndicaciones(item);
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedicaProfSalud_ResponseDTO>> RAU_LeerLista_ReporteAtnMedicaProfSalud(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteAtnMedicaProfSalud(item);
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedicaSecSalud_ResponseDTO>> RAU_LeerLista_ReporteAtnMedicaSecSalud(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteAtnMedicaSecSalud(item);
        }

        public async Task<List<RAU_LeerLista_ReporteSS_ResponseDTO>> RAU_LeerLista_ReporteSS(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteSS(item);
        }

        public async Task<List<RAU_LeerLista_ReporteSospMaltratoAgresor_ResponseDTO>> RAU_LeerLista_ReporteSospMaltratoAgresor(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteSospMaltratoAgresor(item);
        }

        public async Task<List<RAU_LeerLista_ReporteSospMaltratoSitAnatLes_ResponseDTO>> RAU_LeerLista_ReporteSospMaltratoSitAnatLes(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteSospMaltratoSitAnatLes(item);
        }

        public async Task<List<RAU_LeerLista_ReporteSospMaltratoTipoLesion_ResponseDTO>> RAU_LeerLista_ReporteSospMaltratoTipoLesion(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteSospMaltratoTipoLesion(item);
        }

        public async Task<List<RAU_LeerLista_ReporteSeguimientos_ResponseDTO>> RAU_LeerLista_ReporteSeguimientos(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteSeguimientos(item);
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedica_ResponseDTO>> RAU_Leer_ReporteAtnMedica(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_Leer_ReporteAtnMedica(item);
        }

        public async Task<List<RAU_LeerLista_ReporteCierre_ResponseDTO>> RAU_LeerLista_ReporteCierre(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteCierre(item);
        }

        public async Task<List<RAU_LeerLista_ReporteCierreComplicacion_ResponseDTO>> RAU_LeerLista_ReporteCierreComplicacion(RAU_FiltroCve_DTO item)
        {
            return await _repo.RAU_LeerLista_ReporteCierreComplicacion(item);
        }

        public async Task<List<VW_RAU_EventosDTO>> LeerListaEventos_OOAD_ACTIVOS(RAU_sp_GetEventosOOAD_DTO item)
        {
            return await _repo.LeerListaEventos_OOAD_ACTIVOS(item);
        }

        public async Task<List<RAU_sp_GetAllDiagnosticoUnificado_Response_DTO>> RAU_sp_GetAllDiagnosticoUnificado(RAU_sp_GetAllDiagnosticoUnificado_DTO item)
        {
            return await _repo.RAU_sp_GetAllDiagnosticoUnificado(item);
        }
    }
}
