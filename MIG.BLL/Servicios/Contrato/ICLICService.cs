using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface ICLICService
    {
        Task<CLIC_PeriodoCapturaDTO?> PeriodoActivo_Leer(int? iCveUnica);
        Task<List<CLIC_PeriodoCapturaDTO>> PeriodosHistorico_Listar();
        Task<CLIC_CuestionarioVersionDTO?> CuestionarioEstructura_Leer(int iCvePeriodo);
        Task<CLIC_GuarderiaPlantillaEstatusDTO> GuarderiaPlantilla_Leer(int iCvePeriodo, int iCveUnica);
        Task<bool> GuarderiaPlantilla_Confirmar(int iCvePeriodo, int iCveUnica, int iCveUsuario, string? cComentarios);
        Task<bool> GuarderiaPlantilla_AnexarPersonal(int iCvePeriodo, int iCveUnica, int iCveRegistroPersonalUnidad, string cMotivoAnexo, int iCveUsuario);
        Task<bool> GuarderiaPlantilla_RegistrarBaja(int iCveValidacionDetalle, string cMotivoBaja, int iCveUsuario);
        Task<CLIC_EvaluacionDTO?> Evaluacion_ObtenerPorPersona(int iCvePeriodo, int iCveValidacionDetalle);
        Task<int> Evaluacion_GuardarBorrador(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario);
        Task<int> Evaluacion_Finalizar(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario);
        Task<CLIC_CedulaImpresionDTO?> Evaluacion_CedulaImpresion(int iCveEvaluacion);
        Task<CLIC_OOADResumenCumplimientoDTO> OOAD_MonitoreoCumplimiento(int iCvePeriodo, string cCveDelegacion);
        Task<CLIC_NCTableroNacionalDTO> NC_TableroNacional(int iCvePeriodo);
        Task<bool> NC_DesbloquearEvaluacion(int iCveEvaluacion, int iCveUsuarioNC, string cMotivo, string? cOficio);
        Task<bool> NC_CapturaManual(CLIC_CapturaManualNC_DTO dto, int iCveUsuarioNC);
        Task<int> NC_CrearVersion(CLIC_CuestionarioVersionDTO dto, int iCveUsuario);
        Task<int> NC_ProgramarPeriodo(CLIC_ProgramarPeriodo_DTO dto, int iCveUsuario);
        Task<bool> NC_ProrrogaPeriodo(CLIC_ProrrogaPeriodo_DTO dto, int iCveUsuario);
        Task<List<CLIC_CuestionarioVersionDTO>> CuestionarioVersion_Listar();
        Task<CLIC_CuestionarioVersionDTO?> CuestionarioEstructuraPorVersion_Leer(int iCveVersion);
        Task<int> NC_ClonarVersion(CLIC_ClonarVersion_DTO dto, int iCveUsuario);
        Task<bool> NC_ActualizarEscalaGlobal(CLIC_ActualizarEscalaGlobal_DTO dto);
        Task<bool> NC_ActualizarPautaItem(CLIC_ActualizarPautaItem_DTO dto);
        Task<bool> NC_EstablecerVersionVigente(int iCveVersion);
        Task<List<CLIC_NC_PersonalEvaluacion_Item_DTO>> NC_PersonalEvaluaciones_Consultar(CLIC_NC_PersonalEvaluaciones_Filtro_DTO filtro);
        Task<bool> NC_GuardarObservacion(CLIC_NC_Observacion_DTO dto);
        Task<bool> NC_EliminarEvaluacion(CLIC_NC_EliminarEvaluacion_DTO dto);
        Task<bool> NC_ActualizarItem(CLIC_NC_ActualizarItem_DTO dto);
        Task<bool> NC_ActualizarAPIC(CLIC_NC_ActualizarAPIC_DTO dto);
        Task<int> NC_CrearItem(CLIC_NC_CrearItem_DTO dto);
        Task<List<CLIC_SabanaInformacion_Item_DTO>> Reporte_SabanaInformacion(int iCvePeriodo, string? cCveDelegacion, int? iCveUnica);
        Task<List<CLIC_FichaSeguimientoDTO>> FichaSeguimiento_ListarPorEvaluacion(int iCveEvaluacion);
        Task<int> FichaSeguimiento_Guardar(CLIC_FichaSeguimientoGuardar_DTO dto, int iCveUsuario);
        Task<List<CLIC_PersonaHistorialEvaluacionDTO>> Evaluacion_HistorialPorPersona(string cCURP);
    }

    public interface ICLIC_CatalogosService
    {
        Task<List<CLIC_PeriodoCapturaDTO>> ListarPeriodos();
        Task<CLIC_CuestionarioVersionDTO?> ObtenerVersionPorId(int iCveVersion);
        Task<List<CLIC_SabanaInformacion_Item_DTO>> Reporte_SabanaInformacion(int iCvePeriodo, string? cCveDelegacion, int? iCveUnica);
    }
}
