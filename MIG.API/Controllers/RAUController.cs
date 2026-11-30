using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using MIG.Model;
namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RAUController : BaseApiController
    {
        private readonly IRAUService _service;

        public RAUController(IRAUService service)
        {
            _service = service;
        }

        [HttpPost("RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes([FromBody] RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes(item), "RAU/RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes"));
        }

        [HttpPost("RAU_RegistroEvento_Notificacion")]
        public async Task<IActionResult> RAU_RegistroEvento_Notificacion([FromBody] RAU_RegistroEvento_Notificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_Notificacion(item), "RAU/RAU_RegistroEvento_Notificacion"));
        }

        [HttpPost("RAU_EditarEvento_Notificacion")]
        public async Task<IActionResult> RAU_EditarEvento_Notificacion([FromBody] RAU_EditarEvento_Notificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EditarEvento_Notificacion(item), "RAU/RAU_EditarEvento_Notificacion"));
        }

        [HttpPost("RAU_ActualizarEstatus_Notificacion")]
        public async Task<IActionResult> RAU_ActualizarEstatus_Notificacion([FromBody] RAU_ActualizarEstatus_Notificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_ActualizarEstatus_Notificacion(item), "RAU/RAU_ActualizarEstatus_Notificacion"));
        }

        [HttpPost("RAU_sp_GetEventosByUnidad")]
        public async Task<IActionResult> RAU_sp_GetEventosByUnidad([FromBody] RAU_sp_GetEventosByUnidad_DTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetEventosByUnidad(item), "RAU/RAU_sp_GetEventosByUnidad"));
        }

        [HttpPost("RAU_sp_GetAllSignosSintomas")]
        public async Task<IActionResult> RAU_sp_GetAllSignosSintomas([FromBody] RAU_sp_GetAllSignosSintomas_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllSignosSintomas(item), "RAU/RAU_sp_GetAllSignosSintomas"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteCierre")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteCierre([FromBody] RAU_RegistroEvento_ReporteCierre_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteCierre(item), "RAU/RAU_RegistroEvento_ReporteCierre"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAtnMedicaComplicacion")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAtnMedicaComplicacion([FromBody] RAU_EliminarEvento_ReporteAtnMedicaComplicacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAtnMedicaComplicacion(item), "RAU/RAU_EliminarEvento_ReporteAtnMedicaComplicacion"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAtnMedicaIndicaciones")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAtnMedicaIndicaciones([FromBody] RAU_EliminarEvento_ReporteAtnMedicaIndicaciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAtnMedicaIndicaciones(item), "RAU/RAU_EliminarEvento_ReporteAtnMedicaIndicaciones"));
        }

        [HttpPost("RAU_sp_GetAllSitiosAnatomicos")]
        public async Task<IActionResult> RAU_sp_GetAllSitiosAnatomicos([FromBody] RAU_sp_GetAllSitiosAnatomicos_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllSitiosAnatomicos(item), "RAU/RAU_sp_GetAllSitiosAnatomicos"));
        }

        [HttpPost("RAU_sp_GetAllSecciones")]
        public async Task<IActionResult> RAU_sp_GetAllSecciones([FromBody] RAU_sp_GetAllSecciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllSecciones(item), "RAU/RAU_sp_GetAllSecciones"));
        }

        [HttpPost("RAU_sp_GetAllProfesionalesSaludIndico")]
        public async Task<IActionResult> RAU_sp_GetAllProfesionalesSaludIndico([FromBody] RAU_sp_GetAllProfesionalesSaludIndico_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllProfesionalesSaludIndico(item), "RAU/RAU_sp_GetAllProfesionalesSaludIndico"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteSospMaltratoTipoLesion")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteSospMaltratoTipoLesion([FromBody] RAU_EliminarEvento_ReporteSospMaltratoTipoLesion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteSospMaltratoTipoLesion(item), "RAU/RAU_EliminarEvento_ReporteSospMaltratoTipoLesion"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAtnMedicaProfSalud")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAtnMedicaProfSalud([FromBody] RAU_RegistroEvento_ReporteAtnMedicaProfSalud_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAtnMedicaProfSalud(item), "RAU/RAU_RegistroEvento_ReporteAtnMedicaProfSalud"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAccSitAnatLes")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAccSitAnatLes([FromBody] RAU_RegistroEvento_ReporteAccSitAnatLes_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAccSitAnatLes(item), "RAU/RAU_RegistroEvento_ReporteAccSitAnatLes"));
        }

        [HttpPost("RAU_EliminarEvento_Cierre")]
        public async Task<IActionResult> RAU_EliminarEvento_Cierre([FromBody] RAU_EliminarEvento_Cierre_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_Cierre(item), "RAU/RAU_EliminarEvento_Cierre"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteCierreComplicacion")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteCierreComplicacion([FromBody] RAU_EliminarEvento_ReporteCierreComplicacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteCierreComplicacion(item), "RAU/RAU_EliminarEvento_ReporteCierreComplicacion"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAccConsecuencia")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAccConsecuencia([FromBody] RAU_EliminarEvento_ReporteAccConsecuencia_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAccConsecuencia(item), "RAU/RAU_EliminarEvento_ReporteAccConsecuencia"));
        }

        [HttpPost("RAU_sp_GetAllTiposLesion")]
        public async Task<IActionResult> RAU_sp_GetAllTiposLesion([FromBody] RAU_sp_GetAllTiposLesion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllTiposLesion(item), "RAU/RAU_sp_GetAllTiposLesion"));
        }

        [HttpPost("RAU_RegistroEvento_Firma")]
        public async Task<IActionResult> RAU_RegistroEvento_Firma([FromBody] RAU_RegistroEvento_Firma_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_Firma(item), "RAU/RAU_RegistroEvento_Firma"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteSignosSintomas")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteSignosSintomas([FromBody] RAU_EliminarEvento_ReporteSignosSintomas_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteSignosSintomas(item), "RAU/RAU_EliminarEvento_ReporteSignosSintomas"));
        }

        [HttpPost("RAU_sp_GetAllTiposObservador")]
        public async Task<IActionResult> RAU_sp_GetAllTiposObservador([FromBody] RAU_sp_GetAllTiposObservador_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllTiposObservador(item), "RAU/RAU_sp_GetAllTiposObservador"));
        }

        [HttpPost("RAU_EliminarDatosClasificacion")]
        public async Task<IActionResult> RAU_EliminarDatosClasificacion([FromBody] RAU_EliminarDatosClasificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarDatosClasificacion(item), "RAU/RAU_EliminarDatosClasificacion"));
        }

        [HttpPost("RAU_EliminarEventosClasificacion")]
        public async Task<IActionResult> RAU_EliminarEventosClasificacion([FromBody] RAU_EliminarEventosClasificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEventosClasificacion(item), "RAU/RAU_EliminarEventosClasificacion"));
        }

        [HttpPost("RAU_ReporteActualizado")]
        public async Task<IActionResult> RAU_ReporteActualizado([FromBody] RAU_ReporteActualizado_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_ReporteActualizado(item), "RAU/RAU_ReporteActualizado"));
        }

        [HttpPost("RAU_VerificarAlarmas")]
        public async Task<IActionResult> RAU_VerificarAlarmas([FromBody] RAU_VerificarAlarmas_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_VerificarAlarmas(item), "RAU/RAU_VerificarAlarmas"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAtnMedicaIndicaciones")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAtnMedicaIndicaciones([FromBody] RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAtnMedicaIndicaciones(item), "RAU/RAU_RegistroEvento_ReporteAtnMedicaIndicaciones"));
        }

        [HttpPost("RAU_sp_GetAllAgentes")]
        public async Task<IActionResult> RAU_sp_GetAllAgentes([FromBody] RAU_sp_GetAllAgentes_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllAgentes(item), "RAU/RAU_sp_GetAllAgentes"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteSeguimientos")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteSeguimientos([FromBody] RAU_RegistroEvento_ReporteSeguimientos_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteSeguimientos(item), "RAU/RAU_RegistroEvento_ReporteSeguimientos"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAtnMedicaSecSalud")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAtnMedicaSecSalud([FromBody] RAU_EliminarEvento_ReporteAtnMedicaSecSalud_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAtnMedicaSecSalud(item), "RAU/RAU_EliminarEvento_ReporteAtnMedicaSecSalud"));
        }

        [HttpPost("RAU_EliminarEvento_Detalles")]
        public async Task<IActionResult> RAU_EliminarEvento_Detalles([FromBody] RAU_EliminarEvento_Detalles_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_Detalles(item), "RAU/RAU_EliminarEvento_Detalles"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAccAgente")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAccAgente([FromBody] RAU_RegistroEvento_ReporteAccAgente_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAccAgente(item), "RAU/RAU_RegistroEvento_ReporteAccAgente"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAccSitAnatLes")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAccSitAnatLes([FromBody] RAU_EliminarEvento_ReporteAccSitAnatLes_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAccSitAnatLes(item), "RAU/RAU_EliminarEvento_ReporteAccSitAnatLes"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteSospMaltratoAgresor")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteSospMaltratoAgresor([FromBody] RAU_RegistroEvento_ReporteSospMaltratoAgresor_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteSospMaltratoAgresor(item), "RAU/RAU_RegistroEvento_ReporteSospMaltratoAgresor"));
        }

        [HttpPost("RAU_sp_GetAllCampos")]
        public async Task<IActionResult> RAU_sp_GetAllCampos([FromBody] RAU_sp_GetAllCampos_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllCampos(item), "RAU/RAU_sp_GetAllCampos"));
        }

        [HttpPost("RAU_sp_GetEstadisticasEventos")]
        public async Task<IActionResult> RAU_sp_GetEstadisticasEventos()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetEstadisticasEventos(), "RAU/RAU_sp_GetEstadisticasEventos"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteCierreComplicacion")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteCierreComplicacion([FromBody] RAU_RegistroEvento_ReporteCierreComplicacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteCierreComplicacion(item), "RAU/RAU_RegistroEvento_ReporteCierreComplicacion"));
        }

        [HttpPost("RAU_sp_GetAllLugaresEvento")]
        public async Task<IActionResult> RAU_sp_GetAllLugaresEvento([FromBody] RAU_sp_GetAllLugaresEvento_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllLugaresEvento(item), "RAU/RAU_sp_GetAllLugaresEvento"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAccConsecuencia")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAccConsecuencia([FromBody] RAU_RegistroEvento_ReporteAccConsecuencia_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAccConsecuencia(item), "RAU/RAU_RegistroEvento_ReporteAccConsecuencia"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteSignosSintomas")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteSignosSintomas([FromBody] RAU_RegistroEvento_ReporteSignosSintomas_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteSignosSintomas(item), "RAU/RAU_RegistroEvento_ReporteSignosSintomas"));
        }

        [HttpPost("RAU_sp_GetAllComplicaciones")]
        public async Task<IActionResult> RAU_sp_GetAllComplicaciones([FromBody] RAU_sp_GetAllComplicaciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllComplicaciones(item), "RAU/RAU_sp_GetAllComplicaciones"));
        }

        [HttpPost("RAU_sp_GetEventosByDelegacion")]
        public async Task<IActionResult> RAU_sp_GetEventosByDelegacion([FromBody] RAU_sp_GetEventosByDelegacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetEventosByDelegacion(item), "RAU/RAU_sp_GetEventosByDelegacion"));
        }

        [HttpPost("RAU_RegistroEvento_Observaciones")]
        public async Task<IActionResult> RAU_RegistroEvento_Observaciones([FromBody] RAU_RegistroEvento_Observaciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_Observaciones(item), "RAU/RAU_RegistroEvento_Observaciones"));
        }

        [HttpPost("RAU_sp_GetAllSectoresSalud")]
        public async Task<IActionResult> RAU_sp_GetAllSectoresSalud([FromBody] RAU_sp_GetAllSectoresSalud_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllSectoresSalud(item), "RAU/RAU_sp_GetAllSectoresSalud"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAccComoOcurrio")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAccComoOcurrio([FromBody] RAU_EliminarEvento_ReporteAccComoOcurrio_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAccComoOcurrio(item), "RAU/RAU_EliminarEvento_ReporteAccComoOcurrio"));
        }

        [HttpPost("RAU_LeerAlarmaOOAD")]
        public async Task<IActionResult> RAU_LeerAlarmaOOAD([FromBody] RAU_LeerAlarmaOOAD_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerAlarmaOOAD(item), "RAU/RAU_LeerAlarmaOOAD"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAtnMedica")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAtnMedica([FromBody] RAU_RegistroEvento_ReporteAtnMedica_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAtnMedica(item), "RAU/RAU_RegistroEvento_ReporteAtnMedica"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAtnMedicaSeguimientos")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAtnMedicaSeguimientos([FromBody] RAU_EliminarEvento_ReporteAtnMedicaSeguimientos_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAtnMedicaSeguimientos(item), "RAU/RAU_EliminarEvento_ReporteAtnMedicaSeguimientos"));
        }

        [HttpPost("RAU_sp_GetAllFormasOcurrio")]
        public async Task<IActionResult> RAU_sp_GetAllFormasOcurrio([FromBody] RAU_sp_GetAllFormasOcurrio_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllFormasOcurrio(item), "RAU/RAU_sp_GetAllFormasOcurrio"));
        }

        [HttpPost("RAU_sp_GetAllActividades")]
        public async Task<IActionResult> RAU_sp_GetAllActividades([FromBody] RAU_sp_GetAllActividades_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllActividades(item), "RAU/RAU_sp_GetAllActividades"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteSospMaltratoTipoLesion")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteSospMaltratoTipoLesion([FromBody] RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteSospMaltratoTipoLesion(item), "RAU/RAU_RegistroEvento_ReporteSospMaltratoTipoLesion"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteSeguimientoUNO")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteSeguimientoUNO([FromBody] RAU_EliminarEvento_ReporteSeguimientoUNO_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteSeguimientoUNO(item), "RAU/RAU_EliminarEvento_ReporteSeguimientoUNO"));
        }

        [HttpPost("RAU_sp_GetAllConsecuencias")]
        public async Task<IActionResult> RAU_sp_GetAllConsecuencias([FromBody] RAU_sp_GetAllConsecuencias_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllConsecuencias(item), "RAU/RAU_sp_GetAllConsecuencias"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteSospMaltrato")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteSospMaltrato([FromBody] RAU_RegistroEvento_ReporteSospMaltrato_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteSospMaltrato(item), "RAU/RAU_RegistroEvento_ReporteSospMaltrato"));
        }

        [HttpPost("RAU_sp_GetAllEstatus")]
        public async Task<IActionResult> RAU_sp_GetAllEstatus([FromBody] RAU_sp_GetAllEstatus_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllEstatus(item), "RAU/RAU_sp_GetAllEstatus"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAccAgente")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAccAgente([FromBody] RAU_EliminarEvento_ReporteAccAgente_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAccAgente(item), "RAU/RAU_EliminarEvento_ReporteAccAgente"));
        }

        [HttpPost("RAU_sp_GetAllClasificaciones")]
        public async Task<IActionResult> RAU_sp_GetAllClasificaciones([FromBody] RAU_sp_GetAllClasificaciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllClasificaciones(item), "RAU/RAU_sp_GetAllClasificaciones"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteSospMaltratoAgresor")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteSospMaltratoAgresor([FromBody] RAU_EliminarEvento_ReporteSospMaltratoAgresor_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteSospMaltratoAgresor(item), "RAU/RAU_EliminarEvento_ReporteSospMaltratoAgresor"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAccComoOcurrio")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAccComoOcurrio([FromBody] RAU_RegistroEvento_ReporteAccComoOcurrio_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAccComoOcurrio(item), "RAU/RAU_RegistroEvento_ReporteAccComoOcurrio"));
        }

        [HttpPost("RAU_sp_GetAllProfesionalesSalud")]
        public async Task<IActionResult> RAU_sp_GetAllProfesionalesSalud([FromBody] RAU_sp_GetAllProfesionalesSalud_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllProfesionalesSalud(item), "RAU/RAU_sp_GetAllProfesionalesSalud"));
        }

        [HttpPost("RAU_AlarmasOOAD_Verificacion")]
        public async Task<IActionResult> RAU_AlarmasOOAD_Verificacion([FromBody] RAU_AlarmasOOAD_Verificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_AlarmasOOAD_Verificacion(item), "RAU/RAU_AlarmasOOAD_Verificacion"));
        }

        [HttpPost("RAU_sp_GetNotificacionDetalle")]
        public async Task<IActionResult> RAU_sp_GetNotificacionDetalle([FromBody] RAU_sp_GetNotificacionDetalle_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetNotificacionDetalle(item), "RAU/RAU_sp_GetNotificacionDetalle"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAtnMedica")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAtnMedica([FromBody] RAU_EliminarEvento_ReporteAtnMedica_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAtnMedica(item), "RAU/RAU_EliminarEvento_ReporteAtnMedica"));
        }

        [HttpPost("RAU_RegistroEvento_ReporteAtnMedicaSecSalud")]
        public async Task<IActionResult> RAU_RegistroEvento_ReporteAtnMedicaSecSalud([FromBody] RAU_RegistroEvento_ReporteAtnMedicaSecSalud_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_RegistroEvento_ReporteAtnMedicaSecSalud(item), "RAU/RAU_RegistroEvento_ReporteAtnMedicaSecSalud"));
        }

        [HttpPost("RAU_sp_GetAllAgresores")]
        public async Task<IActionResult> RAU_sp_GetAllAgresores([FromBody] RAU_sp_GetAllAgresores_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllAgresores(item), "RAU/RAU_sp_GetAllAgresores"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes([FromBody] RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes(item), "RAU/RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes"));
        }

        [HttpPost("RAU_AlarmasGuard_Verificacion")]
        public async Task<IActionResult> RAU_AlarmasGuard_Verificacion([FromBody] RAU_AlarmasGuard_Verificacion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_AlarmasGuard_Verificacion(item), "RAU/RAU_AlarmasGuard_Verificacion"));
        }

        [HttpPost("RAU_EliminarEvento_ReporteAtnMedicaProfSalud")]
        public async Task<IActionResult> RAU_EliminarEvento_ReporteAtnMedicaProfSalud([FromBody] RAU_EliminarEvento_ReporteAtnMedicaProfSalud_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_EliminarEvento_ReporteAtnMedicaProfSalud(item), "RAU/RAU_EliminarEvento_ReporteAtnMedicaProfSalud"));
        }

        [HttpPost("RAU_sp_GetAllNivelesAtencion")]
        public async Task<IActionResult> RAU_sp_GetAllNivelesAtencion([FromBody] RAU_sp_GetAllNivelesAtencion_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllNivelesAtencion(item), "RAU/RAU_sp_GetAllNivelesAtencion"));
        }

        [HttpPost("RAU_sp_GetAllObservaciones")]
        public async Task<IActionResult> RAU_sp_GetAllObservaciones([FromBody] VW_RAU_ObservacionesDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllObservaciones(item), "RAU/RAU_sp_GetAllObservaciones"));
        }

        [HttpPost("RAU_sp_GetAllDiagnosticoUnificado")]
        public async Task<IActionResult> RAU_sp_GetAllDiagnosticoUnificado([FromBody] RAU_sp_GetAllDiagnosticoUnificado_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_sp_GetAllDiagnosticoUnificado(item), "RAU/RAU_sp_GetAllDiagnosticoUnificado"));
        }

        [HttpPost("RAU_LeerLista_ReporteACCAgente")]
        public async Task<IActionResult> RAU_LeerLista_ReporteACCAgente([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteACCAgente(item), "RAU/RAU_LeerLista_ReporteACCAgente"));
        }

        [HttpPost("RAU_LeerLista_ReporteACCComoOcurrio")]
        public async Task<IActionResult> RAU_LeerLista_ReporteACCComoOcurrio([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteACCComoOcurrio(item), "RAU/RAU_LeerLista_ReporteACCComoOcurrio"));
        }


        [HttpPost("RAU_LeerLista_ReporteACCConsecuencia")]
        public async Task<IActionResult> RAU_LeerLista_ReporteACCConsecuencia([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteACCConsecuencia(item), "RAU/RAU_LeerLista_ReporteACCConsecuencia"));
        }

        [HttpPost("RAU_LeerLista_ReporteACCSitAnatLes")]
        public async Task<IActionResult> RAU_LeerLista_ReporteACCSitAnatLes([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteACCSitAnatLes(item), "RAU/RAU_LeerLista_ReporteACCSitAnatLes"));
        }

        [HttpPost("RAU_LeerLista_ReporteAtnMedicaIndicaciones")]
        public async Task<IActionResult> RAU_LeerLista_ReporteAtnMedicaIndicaciones([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteAtnMedicaIndicaciones(item), "RAU/RAU_LeerLista_ReporteAtnMedicaIndicaciones"));
        }

        [HttpPost("RAU_LeerLista_ReporteAtnMedicaProfSalud")]
        public async Task<IActionResult> RAU_LeerLista_ReporteAtnMedicaProfSalud([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteAtnMedicaProfSalud(item), "RAU/RAU_LeerLista_ReporteAtnMedicaProfSalud"));
        }

        [HttpPost("RAU_LeerLista_ReporteAtnMedicaSecSalud")]
        public async Task<IActionResult> RAU_LeerLista_ReporteAtnMedicaSecSalud([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteAtnMedicaSecSalud(item), "RAU/RAU_LeerLista_ReporteAtnMedicaSecSalud"));
        }

        [HttpPost("RAU_LeerLista_ReporteSS")]
        public async Task<IActionResult> RAU_LeerLista_ReporteSS([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteSS(item), "RAU/RAU_LeerLista_ReporteSS"));
        }

        [HttpPost("RAU_LeerLista_ReporteSospMaltratoAgresor")]
        public async Task<IActionResult> RAU_LeerLista_ReporteSospMaltratoAgresor([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteSospMaltratoAgresor(item), "RAU/RAU_LeerLista_ReporteSospMaltratoAgresor"));
        }

        [HttpPost("RAU_LeerLista_ReporteSospMaltratoSitAnatLes")]
        public async Task<IActionResult> RAU_LeerLista_ReporteSospMaltratoSitAnatLes([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteSospMaltratoSitAnatLes(item), "RAU/RAU_LeerLista_ReporteSospMaltratoSitAnatLes"));
        }

        [HttpPost("RAU_LeerLista_ReporteSospMaltratoTipoLesion")]
        public async Task<IActionResult> RAU_LeerLista_ReporteSospMaltratoTipoLesion([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteSospMaltratoTipoLesion(item), "RAU/RAU_LeerLista_ReporteSospMaltratoTipoLesion"));
        }

        [HttpPost("RAU_LeerLista_ReporteSeguimientos")]
        public async Task<IActionResult> RAU_LeerLista_ReporteSeguimientos([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteSeguimientos(item), "RAU/RAU_LeerLista_ReporteSeguimientos"));
        }

        [HttpPost("RAU_Leer_ReporteAtnMedica")]
        public async Task<IActionResult> RAU_Leer_ReporteAtnMedica([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_Leer_ReporteAtnMedica(item), "RAU/RAU_Leer_ReporteAtnMedica"));
        }

        [HttpPost("RAU_LeerLista_ReporteCierre")]
        public async Task<IActionResult> RAU_LeerLista_ReporteCierre([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteCierre(item), "RAU/RAU_LeerLista_ReporteCierre"));
        }

        [HttpPost("RAU_LeerLista_ReporteCierreComplicacion")]
        public async Task<IActionResult> RAU_LeerLista_ReporteCierreComplicacion([FromBody] RAU_FiltroCve_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RAU_LeerLista_ReporteCierreComplicacion(item), "RAU/RAU_LeerLista_ReporteCierreComplicacion"));
        }

        [HttpPost("LeerListaEventos_OOAD_ACTIVOS")]
        public async Task<IActionResult> LeerListaEventos_OOAD_ACTIVOS([FromBody] RAU_sp_GetEventosOOAD_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.LeerListaEventos_OOAD_ACTIVOS(item), "RAU/LeerListaEventos_OOAD_ACTIVOS"));
        }

    }
}

