using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class CLICService : ICLICService
    {
        private readonly ICLICRepository _repository;

        public CLICService(ICLICRepository repository)
        {
            _repository = repository;
        }

        public async Task<CLIC_PeriodoCapturaDTO?> PeriodoActivo_Leer(int? iCveUnica)
        {
            return await _repository.PeriodoActivo_Leer(iCveUnica);
        }

        public async Task<List<CLIC_PeriodoCapturaDTO>> PeriodosHistorico_Listar()
        {
            return await _repository.PeriodosHistorico_Listar();
        }

        public async Task<CLIC_CuestionarioVersionDTO?> CuestionarioEstructura_Leer(int iCvePeriodo)
        {
            return await _repository.CuestionarioEstructura_Leer(iCvePeriodo);
        }

        public async Task<CLIC_GuarderiaPlantillaEstatusDTO> GuarderiaPlantilla_Leer(int iCvePeriodo, int iCveUnica)
        {
            return await _repository.GuarderiaPlantilla_Leer(iCvePeriodo, iCveUnica);
        }

        public async Task<bool> GuarderiaPlantilla_Confirmar(int iCvePeriodo, int iCveUnica, int iCveUsuario, string? cComentarios)
        {
            if (iCvePeriodo <= 0 || iCveUnica <= 0)
                throw new ArgumentException("Periodo y Guardería son obligatorios.");

            return await _repository.GuarderiaPlantilla_Confirmar(iCvePeriodo, iCveUnica, iCveUsuario, cComentarios);
        }

        public async Task<bool> GuarderiaPlantilla_AnexarPersonal(int iCvePeriodo, int iCveUnica, int iCveRegistroPersonalUnidad, string cMotivoAnexo, int iCveUsuario)
        {
            if (string.IsNullOrWhiteSpace(cMotivoAnexo))
                throw new ArgumentException("El motivo del anexo es obligatorio.");

            return await _repository.GuarderiaPlantilla_AnexarPersonal(iCvePeriodo, iCveUnica, iCveRegistroPersonalUnidad, cMotivoAnexo, iCveUsuario);
        }

        public async Task<bool> GuarderiaPlantilla_RegistrarBaja(int iCveValidacionDetalle, string cMotivoBaja, int iCveUsuario)
        {
            if (string.IsNullOrWhiteSpace(cMotivoBaja))
                throw new ArgumentException("El motivo de baja es obligatorio.");

            return await _repository.GuarderiaPlantilla_RegistrarBaja(iCveValidacionDetalle, cMotivoBaja, iCveUsuario);
        }

        public async Task<CLIC_EvaluacionDTO?> Evaluacion_ObtenerPorPersona(int iCvePeriodo, int iCveValidacionDetalle)
        {
            return await _repository.Evaluacion_ObtenerPorPersona(iCvePeriodo, iCveValidacionDetalle);
        }

        public async Task<int> Evaluacion_GuardarBorrador(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario)
        {
            if (dto.iCvePeriodo <= 0 || dto.iCveValidacionDetalle <= 0)
                throw new ArgumentException("Datos de periodo y colaboradora incompletos.");

            return await _repository.Evaluacion_GuardarBorrador(dto, iCveUsuario);
        }

        public async Task<int> Evaluacion_Finalizar(CLIC_GuardarEvaluacion_DTO dto, int iCveUsuario)
        {
            if (dto.Respuestas == null || dto.Respuestas.Count == 0)
                throw new InvalidOperationException("No se puede finalizar una evaluación sin respuestas.");

            return await _repository.Evaluacion_Finalizar(dto, iCveUsuario);
        }

        public async Task<CLIC_CedulaImpresionDTO?> Evaluacion_CedulaImpresion(int iCveEvaluacion)
        {
            return await _repository.Evaluacion_CedulaImpresion(iCveEvaluacion);
        }

        public async Task<CLIC_OOADResumenCumplimientoDTO> OOAD_MonitoreoCumplimiento(int iCvePeriodo, string cCveDelegacion)
        {
            if (string.IsNullOrEmpty(cCveDelegacion))
                throw new ArgumentException("La clave de delegación es obligatoria para el monitoreo OOAD.");

            return await _repository.OOAD_MonitoreoCumplimiento(iCvePeriodo, cCveDelegacion);
        }

        public async Task<CLIC_NCTableroNacionalDTO> NC_TableroNacional(int iCvePeriodo)
        {
            return await _repository.NC_TableroNacional(iCvePeriodo);
        }

        public async Task<bool> NC_DesbloquearEvaluacion(int iCveEvaluacion, int iCveUsuarioNC, string cMotivo, string? cOficio)
        {
            if (string.IsNullOrWhiteSpace(cMotivo))
                throw new ArgumentException("El motivo de desbloqueo es obligatorio para Nivel Central.");

            return await _repository.NC_DesbloquearEvaluacion(iCveEvaluacion, iCveUsuarioNC, cMotivo, cOficio);
        }

        public async Task<bool> NC_CapturaManual(CLIC_CapturaManualNC_DTO dto, int iCveUsuarioNC)
        {
            if (string.IsNullOrWhiteSpace(dto.cMotivoCapturaManual))
                throw new ArgumentException("El motivo y oficio de la captura manual de Nivel Central son obligatorios.");

            return await _repository.NC_CapturaManual(dto, iCveUsuarioNC);
        }

        public async Task<int> NC_CrearVersion(CLIC_CuestionarioVersionDTO dto, int iCveUsuario)
        {
            if (string.IsNullOrWhiteSpace(dto.cVersion) || string.IsNullOrWhiteSpace(dto.cNombre))
                throw new ArgumentException("La versión y el nombre del cuestionario son obligatorios.");

            return await _repository.NC_CrearVersion(dto, iCveUsuario);
        }

        public async Task<int> NC_ProgramarPeriodo(CLIC_ProgramarPeriodo_DTO dto, int iCveUsuario)
        {
            if (dto.dFechaInicio >= dto.dFechaFinCaptura)
                throw new ArgumentException("La fecha de inicio debe ser anterior a la fecha de fin de captura.");

            return await _repository.NC_ProgramarPeriodo(dto, iCveUsuario);
        }

        public async Task<bool> NC_ProrrogaPeriodo(CLIC_ProrrogaPeriodo_DTO dto, int iCveUsuario)
        {
            if (string.IsNullOrWhiteSpace(dto.cMotivoJustificacion))
                throw new ArgumentException("La justificación de la prórroga es obligatoria.");

            return await _repository.NC_ProrrogaPeriodo(dto, iCveUsuario);
        }

        public async Task<List<CLIC_CuestionarioVersionDTO>> CuestionarioVersion_Listar()
        {
            return await _repository.CuestionarioVersion_Listar();
        }

        public async Task<CLIC_CuestionarioVersionDTO?> CuestionarioEstructuraPorVersion_Leer(int iCveVersion)
        {
            return await _repository.CuestionarioEstructuraPorVersion_Leer(iCveVersion);
        }

        public async Task<int> NC_ClonarVersion(CLIC_ClonarVersion_DTO dto, int iCveUsuario)
        {
            if (dto.iCveVersionOrigen <= 0)
                throw new ArgumentException("La versión de origen es obligatoria.");
            if (string.IsNullOrWhiteSpace(dto.cVersion) || string.IsNullOrWhiteSpace(dto.cNombre))
                throw new ArgumentException("La versión y el nombre del cuestionario son obligatorios.");

            return await _repository.NC_ClonarVersion(dto, iCveUsuario);
        }

        public async Task<bool> NC_ActualizarEscalaGlobal(CLIC_ActualizarEscalaGlobal_DTO dto)
        {
            if (dto.iCveVersion <= 0)
                throw new ArgumentException("El identificador de la versión es obligatorio.");

            return await _repository.NC_ActualizarEscalaGlobal(dto);
        }

        public async Task<bool> NC_ActualizarPautaItem(CLIC_ActualizarPautaItem_DTO dto)
        {
            if (dto.iCveNivelMadurez <= 0)
                throw new ArgumentException("El identificador del nivel es obligatorio.");

            return await _repository.NC_ActualizarPautaItem(dto);
        }

        public async Task<bool> NC_EstablecerVersionVigente(int iCveVersion)
        {
            if (iCveVersion <= 0)
                throw new ArgumentException("El identificador de la versión es obligatorio.");

            return await _repository.NC_EstablecerVersionVigente(iCveVersion);
        }

        public async Task<List<CLIC_NC_PersonalEvaluacion_Item_DTO>> NC_PersonalEvaluaciones_Consultar(CLIC_NC_PersonalEvaluaciones_Filtro_DTO filtro)
        {
            if (filtro.iCvePeriodo <= 0)
                throw new ArgumentException("El periodo de evaluación es obligatorio.");

            return await _repository.NC_PersonalEvaluaciones_Consultar(filtro);
        }

        public async Task<bool> NC_GuardarObservacion(CLIC_NC_Observacion_DTO dto)
        {
            if (dto.iCveEvaluacion <= 0)
                throw new ArgumentException("El identificador de la evaluación es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.cObservacionesNC))
                throw new ArgumentException("La observación supervisora no puede estar vacía.");

            return await _repository.NC_GuardarObservacion(dto);
        }

        public async Task<bool> NC_EliminarEvaluacion(CLIC_NC_EliminarEvaluacion_DTO dto)
        {
            if (dto.iCveEvaluacion <= 0)
                throw new ArgumentException("El identificador de la evaluación es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.cMotivoEliminacion))
                throw new ArgumentException("La justificación de la eliminación es obligatoria para efectos de auditoría.");

            return await _repository.NC_EliminarEvaluacion(dto);
        }

        public async Task<bool> NC_ActualizarItem(CLIC_NC_ActualizarItem_DTO dto)
        {
            if (dto.iCveItem <= 0 || string.IsNullOrWhiteSpace(dto.cDescripcionItem))
                throw new ArgumentException("El identificador y la redacción del ítem son obligatorios.");

            return await _repository.NC_ActualizarItem(dto);
        }

        public async Task<bool> NC_ActualizarAPIC(CLIC_NC_ActualizarAPIC_DTO dto)
        {
            if (dto.iCveAPIC <= 0 || string.IsNullOrWhiteSpace(dto.cNombreAPIC))
                throw new ArgumentException("El identificador y el nombre del APIC son obligatorios.");

            return await _repository.NC_ActualizarAPIC(dto);
        }

        public async Task<int> NC_CrearItem(CLIC_NC_CrearItem_DTO dto)
        {
            if (dto.iCveAPIC <= 0 || string.IsNullOrWhiteSpace(dto.cDescripcionItem))
                throw new ArgumentException("El APIC de pertenencia y la redacción del reactivo son obligatorios.");

            return await _repository.NC_CrearItem(dto);
        }

        public async Task<List<CLIC_SabanaInformacion_Item_DTO>> Reporte_SabanaInformacion(int iCvePeriodo, string? cCveDelegacion, int? iCveUnica)
        {
            return await _repository.Reporte_SabanaInformacion(iCvePeriodo, cCveDelegacion, iCveUnica);
        }

        public async Task<List<CLIC_FichaSeguimientoDTO>> FichaSeguimiento_ListarPorEvaluacion(int iCveEvaluacion)
        {
            if (iCveEvaluacion <= 0) return new List<CLIC_FichaSeguimientoDTO>();
            return await _repository.FichaSeguimiento_ListarPorEvaluacion(iCveEvaluacion);
        }

        public async Task<int> FichaSeguimiento_Guardar(CLIC_FichaSeguimientoGuardar_DTO dto, int iCveUsuario)
        {
            if (dto.iCveEvaluacion <= 0)
                throw new ArgumentException("El identificador de la evaluaciÃ³n es obligatorio.");

            return await _repository.FichaSeguimiento_Guardar(dto, iCveUsuario);
        }

        public async Task<List<CLIC_PersonaHistorialEvaluacionDTO>> Evaluacion_HistorialPorPersona(string cCURP)
        {
            if (string.IsNullOrWhiteSpace(cCURP)) return new List<CLIC_PersonaHistorialEvaluacionDTO>();
            return await _repository.Evaluacion_HistorialPorPersona(cCURP.Trim());
        }
    }

    public class CLIC_CatalogosService : ICLIC_CatalogosService
    {
        private readonly ICLICRepository _repository;

        public CLIC_CatalogosService(ICLICRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CLIC_PeriodoCapturaDTO>> ListarPeriodos()
        {
            return await _repository.PeriodosHistorico_Listar();
        }

        public async Task<CLIC_CuestionarioVersionDTO?> ObtenerVersionPorId(int iCveVersion)
        {
            return await _repository.CuestionarioEstructuraPorVersion_Leer(iCveVersion);
        }

        public async Task<List<CLIC_SabanaInformacion_Item_DTO>> Reporte_SabanaInformacion(int iCvePeriodo, string? cCveDelegacion, int? iCveUnica)
        {
            return await _repository.Reporte_SabanaInformacion(iCvePeriodo, cCveDelegacion, iCveUnica);
        }
    }
}
