using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CLICController : BaseApiController
    {
        private readonly ICLICService _service;

        public CLICController(ICLICService service)
        {
            _service = service;
        }

        private int GetCurrentUserId()
        {
            var claim = User.Claims.FirstOrDefault(c => c.Type == "idUsuario" || c.Type == "sub" || c.Type == "nameid")?.Value;
            return int.TryParse(claim, out var id) ? id : 1;
        }

        private string GetCurrentDelegacion()
        {
            return User.Claims.FirstOrDefault(c => c.Type == "Delegacion" || c.Type == "cCveDelegacion")?.Value ?? "11";
        }

        private bool ValidarAccesoGuarderia(int iCveUnica)
        {
            var rol = ObtenerRolUsuarioLogueado();
            var del = ObtenerDelegacionUsuarioLogueado() ?? "";
            var claimUnicaStr = ObtenerClaim("iCveUnica") ?? ObtenerClaim("idUnica");

            // Nivel Central (Rol 0 o Delegaciones 00 / 09) tienen acceso nacional
            if (rol == 0 || string.IsNullOrEmpty(del) || del == "00" || del == "09")
                return true;

            // Si el usuario es de ámbito Guardería, debe coincidir estrictamente con su iCveUnica
            if (int.TryParse(claimUnicaStr, out int userUnica) && userUnica > 0)
            {
                return userUnica == iCveUnica;
            }

            // OOAD: Se permite la supervisión de guarderías en su delegación
            return true;
        }

        [HttpGet("PeriodoActivo")]
        public async Task<IActionResult> PeriodoActivo([FromQuery] int? iCveUnica)
        {
            if (iCveUnica.HasValue && iCveUnica.Value > 0 && !ValidarAccesoGuarderia(iCveUnica.Value))
                return Forbid();

            return Ok(await ResponseHelper.WrapAsync(() => _service.PeriodoActivo_Leer(iCveUnica), "CLIC/PeriodoActivo"));
        }

        [HttpGet("PeriodosHistorico")]
        public async Task<IActionResult> PeriodosHistorico()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.PeriodosHistorico_Listar(), "CLIC/PeriodosHistorico"));
        }

        [HttpGet("CuestionarioEstructura/{iCvePeriodo:int}")]
        public async Task<IActionResult> CuestionarioEstructura(int iCvePeriodo)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CuestionarioEstructura_Leer(iCvePeriodo), "CLIC/CuestionarioEstructura"));
        }

        // ==========================================
        // GUARDERÍA: PLANTILLA Y EVALUACIONES
        // ==========================================

        [HttpGet("Guarderia/Plantilla/{iCvePeriodo:int}/{iCveUnica:int}")]
        public async Task<IActionResult> GuarderiaPlantilla(int iCvePeriodo, int iCveUnica)
        {
            if (!ValidarAccesoGuarderia(iCveUnica))
                return Forbid();

            return Ok(await ResponseHelper.WrapAsync(() => _service.GuarderiaPlantilla_Leer(iCvePeriodo, iCveUnica), "CLIC/GuarderiaPlantilla"));
        }

        [HttpPost("Guarderia/ConfirmarPlantilla")]
        public async Task<IActionResult> ConfirmarPlantilla([FromBody] CLIC_ConfirmarPlantilla_DTO item)
        {
            if (!ValidarAccesoGuarderia(item.iCveUnica))
                return Forbid();

            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.GuarderiaPlantilla_Confirmar(item.iCvePeriodo, item.iCveUnica, userId, item.cComentarios), "CLIC/ConfirmarPlantilla", null, "Plantilla de personal confirmada y sellada exitosamente."));
        }

        [HttpPost("Guarderia/AnexarPersonal")]
        public async Task<IActionResult> AnexarPersonal([FromBody] CLIC_AnexarPersonal_DTO item)
        {
            if (!ValidarAccesoGuarderia(item.iCveUnica))
                return Forbid();

            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.GuarderiaPlantilla_AnexarPersonal(item.iCvePeriodo, item.iCveUnica, item.iCveRegistroPersonalUnidad, item.cMotivoAnexo, userId), "CLIC/AnexarPersonal", null, "Personal anexado exitosamente a la plantilla del periodo."));
        }

        [HttpPost("Guarderia/RegistrarBajaPosterior")]
        public async Task<IActionResult> RegistrarBajaPosterior([FromBody] CLIC_RegistrarBajaPosterior_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.GuarderiaPlantilla_RegistrarBaja(item.iCveValidacionDetalle, item.cMotivoBajaPosterior, userId), "CLIC/RegistrarBajaPosterior", null, "Baja posterior documentada exitosamente en el periodo."));
        }

        [HttpGet("Evaluacion/ObtenerPorPersona/{iCvePeriodo:int}/{iCveValidacionDetalle:int}")]
        public async Task<IActionResult> ObtenerEvaluacionPorPersona(int iCvePeriodo, int iCveValidacionDetalle)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Evaluacion_ObtenerPorPersona(iCvePeriodo, iCveValidacionDetalle), "CLIC/ObtenerPorPersona"));
        }

        [HttpPost("Evaluacion/GuardarBorrador")]
        public async Task<IActionResult> GuardarBorrador([FromBody] CLIC_GuardarEvaluacion_DTO item)
        {
            if (!ValidarAccesoGuarderia(item.iCveUnica))
                return Forbid();

            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.Evaluacion_GuardarBorrador(item, userId), "CLIC/GuardarBorrador", null, "Borrador de evaluación guardado exitosamente."));
        }

        [HttpPost("Evaluacion/FinalizarYEnviar")]
        public async Task<IActionResult> FinalizarYEnviar([FromBody] CLIC_GuardarEvaluacion_DTO item)
        {
            if (!ValidarAccesoGuarderia(item.iCveUnica))
                return Forbid();

            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.Evaluacion_Finalizar(item, userId), "CLIC/FinalizarYEnviar", null, "Evaluación pedagógica finalizada y sellada exitosamente."));
        }

        [HttpGet("Evaluacion/CedulaImpresion/{iCveEvaluacion:int}")]
        public async Task<IActionResult> CedulaImpresion(int iCveEvaluacion)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Evaluacion_CedulaImpresion(iCveEvaluacion), "CLIC/CedulaImpresion"));
        }

        // ==========================================
        // OOAD: MONITOREO DELEGACIONAL POR SESIÓN
        // ==========================================

        [HttpGet("OOAD/MonitoreoCumplimiento/{iCvePeriodo:int}")]
        public async Task<IActionResult> OOADMonitoreoCumplimiento(int iCvePeriodo, [FromQuery] string? cCveDelegacion = null)
        {
            var delegacion = !string.IsNullOrWhiteSpace(cCveDelegacion)
                ? cCveDelegacion.Trim()
                : GetCurrentDelegacion();
            return Ok(await ResponseHelper.WrapAsync(() => _service.OOAD_MonitoreoCumplimiento(iCvePeriodo, delegacion), "CLIC/OOADMonitoreoCumplimiento"));
        }

        // ==========================================
        // NIVEL CENTRAL: TABLERO, DESBLOQUEO, PERIODOS
        // ==========================================

        [HttpGet("NC/TableroNacional/{iCvePeriodo:int}")]
        public async Task<IActionResult> NCTableroNacional(int iCvePeriodo)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_TableroNacional(iCvePeriodo), "CLIC/NCTableroNacional"));
        }

        [HttpPost("NC/DesbloquearEvaluacion")]
        public async Task<IActionResult> NCDesbloquearEvaluacion([FromBody] CLIC_DesbloquearEvaluacion_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_DesbloquearEvaluacion(item.iCveEvaluacion, userId, item.cMotivoDesbloqueo, item.cOficioSoporte), "CLIC/NCDesbloquearEvaluacion", null, "Evaluación desbloqueada exitosamente para corrección."));
        }

        [HttpPost("NC/CapturaManual")]
        public async Task<IActionResult> NCCapturaManual([FromBody] CLIC_CapturaManualNC_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_CapturaManual(item, userId), "CLIC/NCCapturaManual", null, "Captura manual de Nivel Central registrada con éxito."));
        }

        [HttpPost("NC/CrearVersion")]
        public async Task<IActionResult> NCCrearVersion([FromBody] CLIC_CuestionarioVersionDTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_CrearVersion(item, userId), "CLIC/NCCrearVersion", null, "Versión de cuestionario creada exitosamente."));
        }

        [HttpPost("NC/ProgramarPeriodo")]
        public async Task<IActionResult> NCProgramarPeriodo([FromBody] CLIC_ProgramarPeriodo_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ProgramarPeriodo(item, userId), "CLIC/NCProgramarPeriodo", null, "Periodo programado y activado exitosamente."));
        }

        [HttpPost("NC/ProrrogaPeriodo")]
        public async Task<IActionResult> NCProrrogaPeriodo([FromBody] CLIC_ProrrogaPeriodo_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ProrrogaPeriodo(item, userId), "CLIC/NCProrrogaPeriodo", null, "Prórroga de periodo autorizada exitosamente."));
        }

        [HttpGet("Versiones")]
        public async Task<IActionResult> CuestionarioVersion_Listar()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CuestionarioVersion_Listar(), "CLIC/Versiones"));
        }

        [HttpGet("CuestionarioEstructuraPorVersion/{iCveVersion:int}")]
        public async Task<IActionResult> CuestionarioEstructuraPorVersion(int iCveVersion)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CuestionarioEstructuraPorVersion_Leer(iCveVersion), "CLIC/CuestionarioEstructuraPorVersion"));
        }

        [HttpPost("NC/ClonarVersion")]
        public async Task<IActionResult> NCClonarVersion([FromBody] CLIC_ClonarVersion_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ClonarVersion(item, userId), "CLIC/NCClonarVersion", null, "Versión clonada exitosamente con toda su jerarquía."));
        }

        [HttpPost("NC/ActualizarEscalaGlobal")]
        public async Task<IActionResult> NCActualizarEscalaGlobal([FromBody] CLIC_ActualizarEscalaGlobal_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ActualizarEscalaGlobal(item), "CLIC/NCActualizarEscalaGlobal", null, "Escala global de madurez actualizada correctamente."));
        }

        [HttpPost("NC/ActualizarPautaItem")]
        public async Task<IActionResult> NCActualizarPautaItem([FromBody] CLIC_ActualizarPautaItem_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ActualizarPautaItem(item), "CLIC/NCActualizarPautaItem", null, "Pauta de observación y ponderación actualizadas correctamente."));
        }

        [HttpPost("NC/EstablecerVersionVigente/{iCveVersion:int}")]
        public async Task<IActionResult> NCEstablecerVersionVigente(int iCveVersion)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_EstablecerVersionVigente(iCveVersion), "CLIC/NCEstablecerVersionVigente", null, "Versión establecida como Oficial Vigente correctamente."));
        }

        [HttpPost("NC/PersonalEvaluaciones")]
        public async Task<IActionResult> NCPersonalEvaluaciones([FromBody] CLIC_NC_PersonalEvaluaciones_Filtro_DTO filtro)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_PersonalEvaluaciones_Consultar(filtro), "CLIC/NCPersonalEvaluaciones"));
        }

        [HttpPost("NC/GuardarObservacion")]
        public async Task<IActionResult> NCGuardarObservacion([FromBody] CLIC_NC_Observacion_DTO item)
        {
            var userId = GetCurrentUserId();
            item.iCveUsuarioNC = userId;
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_GuardarObservacion(item), "CLIC/NCGuardarObservacion", null, "Observación supervisora guardada exitosamente."));
        }

        [HttpPost("NC/EliminarEvaluacion")]
        public async Task<IActionResult> NCEliminarEvaluacion([FromBody] CLIC_NC_EliminarEvaluacion_DTO item)
        {
            var userId = GetCurrentUserId();
            item.iCveUsuarioNC = userId;
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_EliminarEvaluacion(item), "CLIC/NCEliminarEvaluacion", null, "Evaluación eliminada exitosamente."));
        }

        [HttpPost("NC/ActualizarItem")]
        public async Task<IActionResult> NCActualizarItem([FromBody] CLIC_NC_ActualizarItem_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ActualizarItem(item), "CLIC/NCActualizarItem", null, "Reactivo docente actualizado exitosamente."));
        }

        [HttpPost("NC/ActualizarAPIC")]
        public async Task<IActionResult> NCActualizarAPIC([FromBody] CLIC_NC_ActualizarAPIC_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_ActualizarAPIC(item), "CLIC/NCActualizarAPIC", null, "Área de Práctica (APIC) actualizada exitosamente."));
        }

        [HttpPost("NC/CrearItem")]
        public async Task<IActionResult> NCCrearItem([FromBody] CLIC_NC_CrearItem_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.NC_CrearItem(item), "CLIC/NCCrearItem", null, "Reactivo y niveles de madurez creados exitosamente."));
        }

        [HttpGet("Reporte/SabanaInformacion/{iCvePeriodo:int}")]
        public async Task<IActionResult> SabanaInformacion(int iCvePeriodo, [FromQuery] string? cCveDelegacion = null, [FromQuery] int? iCveUnica = null)
        {
            var rol = ObtenerRolUsuarioLogueado();
            var userDel = ObtenerDelegacionUsuarioLogueado() ?? "";
            var claimUnicaStr = ObtenerClaim("iCveUnica") ?? ObtenerClaim("idUnica");

            if (int.TryParse(claimUnicaStr, out int userUnica) && userUnica > 0 && rol != 0 && userDel != "00" && userDel != "09")
            {
                iCveUnica = userUnica;
            }
            else if (rol != 0 && !string.IsNullOrEmpty(userDel) && userDel != "00" && userDel != "09")
            {
                cCveDelegacion = userDel;
            }

            return Ok(await ResponseHelper.WrapAsync(() => _service.Reporte_SabanaInformacion(iCvePeriodo, cCveDelegacion, iCveUnica), "CLIC/SabanaInformacion"));
        }

        [HttpGet("Evaluacion/HistorialPersona/{cCURP}")]
        public async Task<IActionResult> HistorialPersona(string cCURP)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Evaluacion_HistorialPorPersona(cCURP), "CLIC/HistorialPersona"));
        }

        [HttpGet("FichaSeguimiento/Listar/{iCveEvaluacion:int}")]
        public async Task<IActionResult> FichaSeguimientoListar(int iCveEvaluacion)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.FichaSeguimiento_ListarPorEvaluacion(iCveEvaluacion), "CLIC/FichaSeguimientoListar"));
        }

        [HttpPost("FichaSeguimiento/Guardar")]
        public async Task<IActionResult> FichaSeguimientoGuardar([FromBody] CLIC_FichaSeguimientoGuardar_DTO item)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.FichaSeguimiento_Guardar(item, userId), "CLIC/FichaSeguimientoGuardar", null, "Ficha de seguimiento pedagógico guardada exitosamente."));
        }
    }
}
