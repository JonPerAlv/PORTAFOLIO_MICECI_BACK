using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class SIMSService : ISIMSService
    {
        private readonly ISIMSRepository _repo;

        public SIMSService(ISIMSRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> SIMS_AlarmasGuard_Actualizar(SIMS_AlarmasGuard_Actualizar_DTO item)
        {
            return await _repo.SIMS_AlarmasGuard_Actualizar(item);
        }

        public async Task<bool> SIMS_EjecucionBrigadasParticiparon_Eliminar(SIMS_EjecucionBrigadasParticiparon_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionBrigadasParticiparon_Eliminar(item);
        }

        public async Task<bool> SIMS_EjecucionEquipoUsado_Eliminar(SIMS_EjecucionEquipoUsado_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoUsado_Eliminar(item);
        }

        public async Task<List<SIMS_ListaEventosGeneralOOAD_Leer_Response_DTO>> SIMS_ListaEventosGeneralOOAD_Leer(SIMS_ListaEventosGeneralOOAD_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosGeneralOOAD_Leer(item);
        }

        public async Task<List<SIMS_AlarmasGuard_Crear_Response_DTO>> SIMS_AlarmasGuard_Crear(SIMS_AlarmasGuard_Crear_DTO item)
        {
            return await _repo.SIMS_AlarmasGuard_Crear(item);
        }

        public async Task<List<SIMS_DatosSimulacro_Leer_Response_DTO>> SIMS_DatosSimulacro_Leer(SIMS_DatosSimulacro_Leer_DTO item)
        {
            return await _repo.SIMS_DatosSimulacro_Leer(item);
        }

        public async Task<List<SIMS_DatosSimulacroGabinete_Crear_Response_DTO>> SIMS_DatosSimulacroGabinete_Crear(SIMS_DatosSimulacroGabinete_Crear_DTO item)
        {
            return await _repo.SIMS_DatosSimulacroGabinete_Crear(item);
        }

        public async Task<bool> SIMS_EjecucionInstitucionApoyo_Eliminar(SIMS_EjecucionInstitucionApoyo_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionInstitucionApoyo_Eliminar(item);
        }

        public async Task<List<dynamic>> SIMS_DatosSimulacroGabinete_Leer(SIMS_DatosSimulacroGabinete_Leer_DTO item)
        {
            return await _repo.SIMS_DatosSimulacroGabinete_Leer(item);
        }

        public async Task<List<SIMS_General_Leer_Response_DTO>> SIMS_General_Leer(SIMS_General_Leer_DTO item)
        {
            return await _repo.SIMS_General_Leer(item);
        }

        public async Task<bool> SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar(SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar(item);
        }

        public async Task<bool> SIMS_EjecucionPersonalEvacuado_Actualizar(SIMS_EjecucionPersonalEvacuado_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionPersonalEvacuado_Actualizar(item);
        }

        public async Task<bool> SIMS_EjecucionInstitucionApoyo_Actualizar(SIMS_EjecucionInstitucionApoyo_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionInstitucionApoyo_Actualizar(item);
        }

        public async Task<List<SIMS_EjecucionInstitucionApoyo_Leer_Response_DTO>> SIMS_EjecucionInstitucionApoyo_Leer(SIMS_EjecucionInstitucionApoyo_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionInstitucionApoyo_Leer(item);
        }

        public async Task<bool> SIMS_DatosSimulacro_Eliminar(SIMS_DatosSimulacro_Eliminar_DTO item)
        {
            return await _repo.SIMS_DatosSimulacro_Eliminar(item);
        }

        public async Task<bool> SIMS_AlarmasOOAD_Verificacion(SIMS_AlarmasOOAD_Verificacion_DTO item)
        {
            return await _repo.SIMS_AlarmasOOAD_Verificacion(item);
        }

        public async Task<List<SIMS_EjecucionParticipantesAutoridades_Crear_Response_DTO>> SIMS_EjecucionParticipantesAutoridades_Crear(SIMS_EjecucionParticipantesAutoridades_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionParticipantesAutoridades_Crear(item);
        }

        public async Task<List<SIMS_sp_GetSimulacrosByDelegacion_Response_DTO>> SIMS_sp_GetSimulacrosByDelegacion(SIMS_sp_GetSimulacrosByDelegacion_DTO item)
        {
            return await _repo.SIMS_sp_GetSimulacrosByDelegacion(item);
        }

        public async Task<List<SIMS_EjecucionBrigadasParticiparon_Leer_Response_DTO>> SIMS_EjecucionBrigadasParticiparon_Leer(SIMS_EjecucionBrigadasParticiparon_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionBrigadasParticiparon_Leer(item);
        }

        public async Task<List<SIMS_sp_GetPorcentajeCumplimientoByDelegacion_Response_DTO>> SIMS_sp_GetPorcentajeCumplimientoByDelegacion(SIMS_sp_GetPorcentajeCumplimientoByDelegacion_DTO item)
        {
            return await _repo.SIMS_sp_GetPorcentajeCumplimientoByDelegacion(item);
        }

        public async Task<bool> SIMS_AlarmasGuard_Eliminar(SIMS_AlarmasGuard_Eliminar_DTO item)
        {
            return await _repo.SIMS_AlarmasGuard_Eliminar(item);
        }

        public async Task<bool> SIMS_DatosSimulacroGabinete_Eliminar(SIMS_DatosSimulacroGabinete_Eliminar_DTO item)
        {
            return await _repo.SIMS_DatosSimulacroGabinete_Eliminar(item);
        }

        public async Task<bool> SIMS_EvaluacionGeneral_Eliminar(SIMS_EvaluacionGeneral_Eliminar_DTO item)
        {
            return await _repo.SIMS_EvaluacionGeneral_Eliminar(item);
        }

        public async Task<bool> SIMS_DatosSimulacroGabinete_Actualizar(SIMS_DatosSimulacroGabinete_Actualizar_DTO item)
        {
            return await _repo.SIMS_DatosSimulacroGabinete_Actualizar(item);
        }

        public async Task<bool> SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar(SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar(item);
        }

        public async Task<List<SIMS_sp_GetEstadisticasSimulacros_Response_DTO>> SIMS_sp_GetEstadisticasSimulacros()
        {
            return await _repo.SIMS_sp_GetEstadisticasSimulacros();
        }

        public async Task<List<SIMS_ListaEventosAnual_Leer_Response_DTO>> SIMS_ListaEventosAnual_Leer(SIMS_ListaEventosAnual_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosAnual_Leer(item);
        }

        public async Task<bool> SIMS_EjecucionPersonalEvacuado_Eliminar(SIMS_EjecucionPersonalEvacuado_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionPersonalEvacuado_Eliminar(item);
        }

        public async Task<bool> SIMS_EvaluacionGeneral_Actualizar(SIMS_EvaluacionGeneral_Actualizar_DTO item)
        {
            return await _repo.SIMS_EvaluacionGeneral_Actualizar(item);
        }

        public async Task<List<SIMS_EjecucionParticipantesAutoridades_Leer_Response_DTO>> SIMS_EjecucionParticipantesAutoridades_Leer(SIMS_EjecucionParticipantesAutoridades_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionParticipantesAutoridades_Leer(item);
        }

        public async Task<List<SIMS_EjecucionEquipoUsado_Crear_Response_DTO>> SIMS_EjecucionEquipoUsado_Crear(SIMS_EjecucionEquipoUsado_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoUsado_Crear(item);
        }

        public async Task<List<SIMS_ListaEventosOOAD_Leer_Response_DTO>> SIMS_ListaEventosOOAD_Leer(SIMS_ListaEventosOOAD_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosOOAD_Leer(item);
        }

        public async Task<List<dynamic>> SIMS_EvaluacionGeneral_Leer(SIMS_EvaluacionGeneral_Leer_DTO item)
        {
            return await _repo.SIMS_EvaluacionGeneral_Leer(item);
        }

        public async Task<List<SIMS_EvaluacionGeneral_Crear_Response_DTO>> SIMS_EvaluacionGeneral_Crear(SIMS_EvaluacionGeneral_Crear_DTO item)
        {
            return await _repo.SIMS_EvaluacionGeneral_Crear(item);
        }

        public async Task<List<dynamic>> SIMS_EvaluacionGeneralDetalle_Leer(SIMS_EvaluacionGeneralDetalle_Leer_DTO item)
        {
            return await _repo.SIMS_EvaluacionGeneralDetalle_Leer(item);
        }

        public async Task<List<SIMS_EjecucionPersonalEvacuado_Crear_Response_DTO>> SIMS_EjecucionPersonalEvacuado_Crear(SIMS_EjecucionPersonalEvacuado_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionPersonalEvacuado_Crear(item);
        }

        public async Task<bool> SIMS_EjecucionEquipoUsado_Actualizar(SIMS_EjecucionEquipoUsado_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoUsado_Actualizar(item);
        }

        public async Task<List<dynamic>> SIMS_Ejecucion_Leer(SIMS_Ejecucion_Leer_DTO item)
        {
            return await _repo.SIMS_Ejecucion_Leer(item);
        }

        public async Task<bool> SIMS_EjecucionParticipantesAutoridades_Eliminar(SIMS_EjecucionParticipantesAutoridades_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionParticipantesAutoridades_Eliminar(item);
        }

        public async Task<List<SIMS_General_Crear_Response_DTO>> SIMS_General_Crear(SIMS_General_Crear_DTO item)
        {
            return await _repo.SIMS_General_Crear(item);
        }

        public async Task<List<SIMS_EjecucionBrigadasParticiparon_Crear_Response_DTO>> SIMS_EjecucionBrigadasParticiparon_Crear(SIMS_EjecucionBrigadasParticiparon_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionBrigadasParticiparon_Crear(item);
        }

        public async Task<List<SIMS_EjecucionEquipoInstalado_Senalizado_Crear_Response_DTO>> SIMS_EjecucionEquipoInstalado_Senalizado_Crear(SIMS_EjecucionEquipoInstalado_Senalizado_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoInstalado_Senalizado_Crear(item);
        }

        public async Task<bool> SIMS_EjecucionSIAlertamiento_Actualizar(SIMS_EjecucionSIAlertamiento_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionSIAlertamiento_Actualizar(item);
        }

        public async Task<bool> SIMS_AlarmasGuard_Verificacion(SIMS_AlarmasGuard_Verificacion_DTO item)
        {
            return await _repo.SIMS_AlarmasGuard_Verificacion(item);
        }

        public async Task<List<SIMS_Modelo_Response_DTO>> SIMS_Modelo(SIMS_Modelo_DTO item)
        {
            return await _repo.SIMS_Modelo(item);
        }

        public async Task<List<SIMS_AlarmasOOAD_Crear_Response_DTO>> SIMS_AlarmasOOAD_Crear(SIMS_AlarmasOOAD_Crear_DTO item)
        {
            return await _repo.SIMS_AlarmasOOAD_Crear(item);
        }

        public async Task<List<SIMS_ListaEventosGuarderia_Leer_Response_DTO>> SIMS_ListaEventosGuarderia_Leer(SIMS_ListaEventosGuarderia_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosGuarderia_Leer(item);
        }

        public async Task<List<SIMS_Ejecucion_Crear_Response_DTO>> SIMS_Ejecucion_Crear(SIMS_Ejecucion_Crear_DTO item)
        {
            return await _repo.SIMS_Ejecucion_Crear(item);
        }

        public async Task<bool> SIMS_AlarmasOOAD_Eliminar(SIMS_AlarmasOOAD_Eliminar_DTO item)
        {
            return await _repo.SIMS_AlarmasOOAD_Eliminar(item);
        }

        public async Task<bool> SIMS_EjecucionParticipantesAutoridades_Actualizar(SIMS_EjecucionParticipantesAutoridades_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionParticipantesAutoridades_Actualizar(item);
        }

        public async Task<List<SIMS_sp_GetConteoSimulacrosByUnidad_Response_DTO>> SIMS_sp_GetConteoSimulacrosByUnidad(SIMS_sp_GetConteoSimulacrosByUnidad_DTO item)
        {
            return await _repo.SIMS_sp_GetConteoSimulacrosByUnidad(item);
        }

        public async Task<List<SIMS_EjecucionInstitucionApoyo_Crear_Response_DTO>> SIMS_EjecucionInstitucionApoyo_Crear(SIMS_EjecucionInstitucionApoyo_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionInstitucionApoyo_Crear(item);
        }

        public async Task<bool> Existe_SIMS_GuarderiaFecha(SIMS_ListaEventosGuarderia_Leer_DTO item)
        {
            return await _repo.Existe_SIMS_GuarderiaFecha(item);
        }

        public async Task<bool> SIMS_Ejecucion_Eliminar(SIMS_Ejecucion_Eliminar_DTO item)
        {
            return await _repo.SIMS_Ejecucion_Eliminar(item);
        }

        public async Task<bool> SIMS_DatosSimulacro_Actualizar(SIMS_DatosSimulacro_Actualizar_DTO item)
        {
            return await _repo.SIMS_DatosSimulacro_Actualizar(item);
        }

        public async Task<List<SIMS_sp_GetSimulacrosByUnidad_Response_DTO>> SIMS_sp_GetSimulacrosByUnidad(SIMS_sp_GetSimulacrosByUnidad_DTO item)
        {
            return await _repo.SIMS_sp_GetSimulacrosByUnidad(item);
        }

        public async Task<bool> SIMS_AlarmasOOAD_Actualizar(SIMS_AlarmasOOAD_Actualizar_DTO item)
        {
            return await _repo.SIMS_AlarmasOOAD_Actualizar(item);
        }

        public async Task<List<SIMS_EjecucionPersonalEvacuado_Leer_Response_DTO>> SIMS_EjecucionPersonalEvacuado_Leer(SIMS_EjecucionPersonalEvacuado_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionPersonalEvacuado_Leer(item);
        }

        public async Task<bool> SIMS_EjecucionSIAlertamiento_Eliminar(SIMS_EjecucionSIAlertamiento_Eliminar_DTO item)
        {
            return await _repo.SIMS_EjecucionSIAlertamiento_Eliminar(item);
        }

        public async Task<List<SIMS_AlarmasGuard_Leer_Response_DTO>> SIMS_AlarmasGuard_Leer(SIMS_AlarmasGuard_Leer_DTO item)
        {
            return await _repo.SIMS_AlarmasGuard_Leer(item);
        }

        public async Task<List<SIMS_EjecucionEquipoUsado_Leer_Response_DTO>> SIMS_EjecucionEquipoUsado_Leer(SIMS_EjecucionEquipoUsado_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoUsado_Leer(item);
        }

        public async Task<bool> SIMS_General_Actualizar(SIMS_General_Actualizar_DTO item)
        {
            return await _repo.SIMS_General_Actualizar(item);
        }

        public async Task<List<SIMS_ListaEventosGeneralGuarderia_Leer_Response_DTO>> SIMS_ListaEventosGeneralGuarderia_Leer(SIMS_ListaEventosGeneralGuarderia_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosGeneralGuarderia_Leer(item);
        }

        public async Task<bool> SIMS_Registro_Ejecucion(SIMS_Registro_Ejecucion_DTO item)
        {
            return await _repo.SIMS_Registro_Ejecucion(item);
        }

        public async Task<List<SIMS_EjecucionSIAlertamiento_Crear_Response_DTO>> SIMS_EjecucionSIAlertamiento_Crear(SIMS_EjecucionSIAlertamiento_Crear_DTO item)
        {
            return await _repo.SIMS_EjecucionSIAlertamiento_Crear(item);
        }

        public async Task<List<SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO>> SIMS_ListaEventosOOADCumplimiento_Leer(SIMS_ListaEventosOOADCumplimiento_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosOOADCumplimiento_Leer(item);
        }

        public async Task<List<SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO>> SIMS_ListaEventosGuardCumplimiento_Leer(SIMS_ListaEventosGuardCumplimiento_Leer_DTO item)
        {
            return await _repo.SIMS_ListaEventosGuardCumplimiento_Leer(item);
        }

        public async Task<bool> SIMS_General_Eliminar(SIMS_General_Eliminar_DTO item)
        {
            return await _repo.SIMS_General_Eliminar(item);
        }

        public async Task<List<SIMS_AlarmasOOAD_Leer_Response_DTO>> SIMS_AlarmasOOAD_Leer(SIMS_AlarmasOOAD_Leer_DTO item)
        {
            return await _repo.SIMS_AlarmasOOAD_Leer(item);
        }

        public async Task<List<SIMS_DatosSimulacro_Crear_Response_DTO>> SIMS_DatosSimulacro_Crear(SIMS_DatosSimulacro_Crear_DTO item)
        {
            return await _repo.SIMS_DatosSimulacro_Crear(item);
        }

        public async Task<List<SIMS_EjecucionEquipoInstalado_Senalizado_Leer_Response_DTO>> SIMS_EjecucionEquipoInstalado_Senalizado_Leer(SIMS_EjecucionEquipoInstalado_Senalizado_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionEquipoInstalado_Senalizado_Leer(item);
        }

        public async Task<List<SIMS_EjecucionSIAlertamiento_Leer_Response_DTO>> SIMS_EjecucionSIAlertamiento_Leer(SIMS_EjecucionSIAlertamiento_Leer_DTO item)
        {
            return await _repo.SIMS_EjecucionSIAlertamiento_Leer(item);
        }

        public async Task<bool> SIMS_Ejecucion_Actualizar(SIMS_Ejecucion_Actualizar_DTO item)
        {
            return await _repo.SIMS_Ejecucion_Actualizar(item);
        }

        public async Task<bool> SIMS_EjecucionBrigadasParticiparon_Actualizar(SIMS_EjecucionBrigadasParticiparon_Actualizar_DTO item)
        {
            return await _repo.SIMS_EjecucionBrigadasParticiparon_Actualizar(item);
        }

        public async Task<List<SIMS_Eliminar_Registro_Response_DTO>> SIMS_Eliminar_Registro(SIMS_Eliminar_Registro_DTO item)
        {
            return await _repo.SIMS_Eliminar_Registro(item);
        }

    }
}
