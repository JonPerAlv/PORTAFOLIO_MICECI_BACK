using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface ISIMS_CatalogosService
    {
        Task<bool> Editar_SIMS_CatBrigadas(SIMS_CatBrigadasDTO item);
        Task<List<SIMS_CatBrigadasDTO>> Leer_SIMS_CatBrigadas();
        Task<List<SIMS_CatBrigadasDTO>> Leer_SIMS_CatBrigadas_Activo();
        Task<bool> Registro_SIMS_CatBrigadas(SIMS_CatBrigadasDTO item);
        Task<bool> Editar_SIMS_CatCalificacionEvaluacionGeneral(SIMS_CatCalificacionEvaluacionGeneralDTO item);
        Task<List<SIMS_CatCalificacionEvaluacionGeneralDTO>> Leer_SIMS_CatCalificacionEvaluacionGeneral();
        Task<List<SIMS_CatCalificacionEvaluacionGeneralDTO>> Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo();
        Task<bool> Registro_SIMS_CatCalificacionEvaluacionGeneral(SIMS_CatCalificacionEvaluacionGeneralDTO item);
        Task<bool> Editar_SIMS_CatEquipoUtilizado(SIMS_CatEquipoUtilizadoDTO item);
        Task<List<SIMS_CatEquipoUtilizadoDTO>> Leer_SIMS_CatEquipoUtilizado();
        Task<List<SIMS_CatEquipoUtilizadoDTO>> Leer_SIMS_CatEquipoUtilizado_Activo();
        Task<bool> Registro_SIMS_CatEquipoUtilizado(SIMS_CatEquipoUtilizadoDTO item);
        Task<bool> Editar_SIMS_CatEvaluacionGeneral(SIMS_CatEvaluacionGeneralDTO item);
        Task<List<SIMS_CatEvaluacionGeneralDTO>> Leer_SIMS_CatEvaluacionGeneral();
        Task<List<SIMS_CatEvaluacionGeneralDTO>> Leer_SIMS_CatEvaluacionGeneral_Activo();
        Task<bool> Registro_SIMS_CatEvaluacionGeneral(SIMS_CatEvaluacionGeneralDTO item);
        Task<bool> Editar_SIMS_CatHipotesisPlanteada(SIMS_CatHipotesisPlanteadaDTO item);
        Task<List<SIMS_CatHipotesisPlanteadaDTO>> Leer_SIMS_CatHipotesisPlanteada();
        Task<List<SIMS_CatHipotesisPlanteadaDTO>> Leer_SIMS_CatHipotesisPlanteada_Activo();
        Task<bool> Registro_SIMS_CatHipotesisPlanteada(SIMS_CatHipotesisPlanteadaDTO item);
        Task<bool> Editar_SIMS_CatInstitucionApoyo(SIMS_CatInstitucionApoyoDTO item);
        Task<List<SIMS_CatInstitucionApoyoDTO>> Leer_SIMS_CatInstitucionApoyo();
        Task<List<SIMS_CatInstitucionApoyoDTO>> Leer_SIMS_CatInstitucionApoyo_Activo();
        Task<bool> Registro_SIMS_CatInstitucionApoyo(SIMS_CatInstitucionApoyoDTO item);
        Task<bool> Editar_SIMS_CatMotivoSinSimulacro(SIMS_CatMotivoSinSimulacroDTO item);
        Task<List<SIMS_CatMotivoSinSimulacroDTO>> Leer_SIMS_CatMotivoSinSimulacro();
        Task<List<SIMS_CatMotivoSinSimulacroDTO>> Leer_SIMS_CatMotivoSinSimulacro_Activo();
        Task<bool> Registro_SIMS_CatMotivoSinSimulacro(SIMS_CatMotivoSinSimulacroDTO item);
        Task<bool> Editar_SIMS_CatParticipantesAutoridades(SIMS_CatParticipantesAutoridadesDTO item);
        Task<List<SIMS_CatParticipantesAutoridadesDTO>> Leer_SIMS_CatParticipantesAutoridades();
        Task<List<SIMS_CatParticipantesAutoridadesDTO>> Leer_SIMS_CatParticipantesAutoridades_Activo();
        Task<bool> Registro_SIMS_CatParticipantesAutoridades(SIMS_CatParticipantesAutoridadesDTO item);
        Task<bool> Editar_SIMS_CatPersonalEvacuado(SIMS_CatPersonalEvacuadoDTO item);
        Task<List<SIMS_CatPersonalEvacuadoDTO>> Leer_SIMS_CatPersonalEvacuado();
        Task<List<SIMS_CatPersonalEvacuadoDTO>> Leer_SIMS_CatPersonalEvacuado_Activo();
        Task<bool> Registro_SIMS_CatPersonalEvacuado(SIMS_CatPersonalEvacuadoDTO item);
        Task<bool> Editar_SIMS_CatSIAlertamiento(SIMS_CatSIAlertamientoDTO item);
        Task<List<SIMS_CatSIAlertamientoDTO>> Leer_SIMS_CatSIAlertamiento();
        Task<List<SIMS_CatSIAlertamientoDTO>> Leer_SIMS_CatSIAlertamiento_Activo();
        Task<bool> Registro_SIMS_CatSIAlertamiento(SIMS_CatSIAlertamientoDTO item);
        Task<bool> Editar_SIMS_CatSimulacroGabinete(SIMS_CatSimulacroGabineteDTO item);
        Task<List<SIMS_CatSimulacroGabineteDTO>> Leer_SIMS_CatSimulacroGabinete();
        Task<List<SIMS_CatSimulacroGabineteDTO>> Leer_SIMS_CatSimulacroGabinete_Activo();
        Task<bool> Registro_SIMS_CatSimulacroGabinete(SIMS_CatSimulacroGabineteDTO item);
        Task<bool> Editar_SIMS_CatTipoEvacuacion(SIMS_CatTipoEvacuacionDTO item);
        Task<List<SIMS_CatTipoEvacuacionDTO>> Leer_SIMS_CatTipoEvacuacion();
        Task<List<SIMS_CatTipoEvacuacionDTO>> Leer_SIMS_CatTipoEvacuacion_Activo();
        Task<bool> Registro_SIMS_CatTipoEvacuacion(SIMS_CatTipoEvacuacionDTO item);
        Task<bool> Editar_SIMS_CatTipoParticipacion(SIMS_CatTipoParticipacionDTO item);
        Task<List<SIMS_CatTipoParticipacionDTO>> Leer_SIMS_CatTipoParticipacion();
        Task<List<SIMS_CatTipoParticipacionDTO>> Leer_SIMS_CatTipoParticipacion_Activo();
        Task<bool> Registro_SIMS_CatTipoParticipacion(SIMS_CatTipoParticipacionDTO item);
    }
}

