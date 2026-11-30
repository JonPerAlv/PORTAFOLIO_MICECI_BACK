using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResponseHelper = MIG.API.Helpers.ResponseHelper;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using MIG.Utility;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MPSController : BaseApiController
    {
        private readonly IMPSService _iMPSService;

        public MPSController(IMPSService iMPSService)
        {
            _iMPSService = iMPSService;
        }

        [HttpPost]
        [Route("MPS_DeleteCalendarizacionAnio/{iAnio:int}")]
        public async Task<IActionResult> MPS_DeleteCalendarizacionAnio([FromRoute] int iAnio)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_DeleteCalendarizacionAnio(iAnio), "MPS/MPS_DeleteCalendarizacionAnio"));
        }

        [HttpPost]
        [Route("MPS_GuardarCalendarizacionLote")]
        public async Task<IActionResult> MPS_GuardarCalendarizacionLote([FromBody] MPS_GuardarCalendarizacionLoteDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_GuardarCalendarizacionLote(item), "MPS/MPS_GuardarCalendarizacionLote"));
        }

        [HttpPost]
        [Route("MPS_DeleteVisitaGuarderia")]
        public async Task<IActionResult> MPS_DeleteVisitaGuarderia([FromBody] MPS_VisitaGuarderiaDTO item)
        {
            if (item == null || item.iCveVisita == null || item.iCveVisita <= 0)
            {
                return Ok(new Response<bool> { status = false, msg = "El identificador de visita es obligatorio." });
            }
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_DeleteVisitaGuarderia((int)item.iCveVisita), "MPS/MPS_DeleteVisitaGuarderia"));
        }

        [HttpPost]
        [Route("MPS_GestionEstatusCalendarizacion")]
        public async Task<IActionResult> MPS_GestionEstatusCalendarizacion([FromBody] MPS_EstatusCalendarizacionDTO fecha)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_GestionEstatusCalendarizacion(fecha), "MPS/MPS_GestionEstatusCalendarizacion"));
        }

        [HttpGet]
        [Route("MPS_LeerListaCalendarizacionAnio/{iAnio:int}")]
        public async Task<IActionResult> MPS_LeerListaCalendarizacionAnio([FromRoute] int iAnio)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaCalendarizacionAnio(iAnio), "MPS/MPS_LeerListaCalendarizacionAnio"));
        }

        [HttpGet]
        [Route("MPS_LeerListaVisitaGuarderia/{iCveUnica:int}")]
        public async Task<IActionResult> MPS_LeerListaVisitaGuarderia([FromRoute] int iCveUnica)
        {
            var idGuarderia = ResolverAmbitoGuarderia(iCveUnica) ?? iCveUnica;
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaVisitaGuarderia(idGuarderia), "MPS/MPS_LeerListaVisitaGuarderia"));
        }

        [HttpGet]
        [Route("MPS_LeerRespuestasGuardadas/{iCveVisita:int}")]
        public async Task<IActionResult> MPS_LeerRespuestasGuardadas([FromRoute] int iCveVisita)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerRespuestasGuardadas(iCveVisita), "MPS/MPS_LeerRespuestasGuardadas"));
        }

        [HttpGet]
        [Route("MPS_LeerDetalleActualVisita/{iCveVisita:int}")]
        public async Task<IActionResult> MPS_LeerDetalleActualVisita([FromRoute] int iCveVisita)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerDetalleActualVisita(iCveVisita), "MPS/MPS_LeerDetalleActualVisita"));
        }

        [HttpGet]
        [Route("MPS_LeerRespuestasReporteVisita/{iCveVisita:int}")]
        public async Task<IActionResult> MPS_LeerRespuestasReporteVisita([FromRoute] int iCveVisita)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerRespuestasReporteVisita(iCveVisita), "MPS/MPS_LeerRespuestasReporteVisita"));
        }

        [HttpGet]
        [Route("MPS_LeerListaEstatusCalendarizacion")]
        public async Task<IActionResult> MPS_LeerListaEstatusCalendarizacion()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaEstatusCalendarizacion(), "MPS/MPS_LeerListaEstatusCalendarizacion"));
        }

        [HttpGet]
        [Route("MPS_LeerListaTiposRespuesta")]
        public async Task<IActionResult> MPS_LeerListaTiposRespuesta()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaTiposRespuesta(), "MPS/MPS_LeerListaTiposRespuesta"));
        }

        [HttpPost]
        [Route("MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta")]
        public async Task<IActionResult> MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta([FromBody] V_MPS_VisitasDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta(item), "MPS/MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta"));
        }

        [HttpPost]
        [Route("MPS_GuardarRespuestas")]
        public async Task<IActionResult> MPS_GuardarRespuestas([FromBody] VSPMPSDatosGuardarDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_GuardarRespuestas(item), "MPS/MPS_GuardarRespuestas"));
        }

        [HttpPost]
        [Route("MPS_RegistroCalendarizacion")]
        public async Task<IActionResult> MPS_RegistroCalendarizacion([FromBody] MPS_CalendarizacionDTO fecha)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_RegistroCalendarizacion(fecha), "MPS/MPS_RegistroCalendarizacion"));
        }

        [HttpPost]
        [Route("MPS_RegistroVisitaGuarderia")]
        public async Task<IActionResult> MPS_RegistroVisitaGuarderia([FromBody] MPS_VisitaGuarderiaDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_RegistroVisitaGuarderia(item), "MPS/MPS_RegistroVisitaGuarderia"));
        }

        [HttpPost]
        [Route("MPS_ReprogramarVisitaGuarderia")]
        public async Task<IActionResult> MPS_ReprogramarVisitaGuarderia([FromBody] MPS_VisitaHistorialDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_ReprogramarVisitaGuarderia(item), "MPS/MPS_ReprogramarVisitaGuarderia"));
        }

        [HttpPost]
        [Route("MPS_CancelarVisitaGuarderia")]
        public async Task<IActionResult> MPS_CancelarVisitaGuarderia([FromBody] MPS_VisitaHistorialDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_CancelarVisitaGuarderia(item), "MPS/MPS_CancelarVisitaGuarderia"));
        }

        [HttpPost]
        [Route("MPS_NoValidadaVisitaGuarderia")]
        public async Task<IActionResult> MPS_NoValidadaVisitaGuarderia([FromBody] MPS_VisitaHistorialDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_NoValidadaVisitaGuarderia(item), "MPS/MPS_NoValidadaVisitaGuarderia"));
        }

        [HttpPost]
        [Route("MPS_UpdateEstatusVisitaGuarderia")]
        public async Task<IActionResult> MPS_UpdateEstatusVisitaGuarderia([FromBody] MPS_VisitaHistorialDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_UpdateEstatusVisitaGuarderia(item), "MPS/MPS_UpdateEstatusVisitaGuarderia"));
        }

        [HttpPost]
        [Route("VPS_MPS_ReadGuarderiasAsignadas")]
        public async Task<IActionResult> VPS_MPS_ReadGuarderiasAsignadas([FromBody] VSP_MPS_ReadGuarderiasDTO item)
        {
            if (item != null)
            {
                item.cCveDelegacion = ResolverAmbitoDelegacion(item.cCveDelegacion);
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.VPS_MPS_ReadGuarderiasAsignadas(item), "MPS/VPS_MPS_ReadGuarderiasAsignadas"));
        }

        [HttpPost]
        [Route("VPS_MPS_ReadGuarderiasPorAsignar")]
        public async Task<IActionResult> VPS_MPS_ReadGuarderiasPorAsignar([FromBody] VSP_MPS_ReadGuarderiasDTO item)
        {
            if (item != null)
            {
                item.cCveDelegacion = ResolverAmbitoDelegacion(item.cCveDelegacion);
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.VPS_MPS_ReadGuarderiasPorAsignar(item), "MPS/VPS_MPS_ReadGuarderiasPorAsignar"));
        }

        [HttpPost]
        [Route("MPS_RegistroRespuesta")]
        public async Task<IActionResult> MPS_RegistroRespuesta([FromBody] MPS_RespuestasDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_RegistroRespuesta(item), "MPS/MPS_RegistroRespuesta"));
        }

        [HttpGet]
        [Route("MPS_LeerListaRespuestasGuardadas/{iCveVisita:int}")]
        public async Task<IActionResult> MPS_LeerListaRespuestasGuardadas([FromRoute] int iCveVisita)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaRespuestasGuardadas(iCveVisita), "MPS/MPS_LeerListaRespuestasGuardadas"));
        }

        [HttpGet]
        [Route("MPS_LeerListaHistorialVisitaGuarderia/{iCveVisita:int}")]
        public async Task<IActionResult> MPS_LeerListaHistorialVisitaGuarderia([FromRoute] int iCveVisita)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerListaHistorialVisitaGuarderia(iCveVisita), "MPS/MPS_LeerListaHistorialVisitaGuarderia"));
        }

        [HttpPost]
        [Route("MPS_LeerDetalleProgramacionesAnio")]
        public async Task<IActionResult> MPS_LeerDetalleProgramacionesAnio([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerDetalleProgramacionesAnio(item), "MPS/MPS_LeerDetalleProgramacionesAnio"));
        }

        [HttpPost]
        [Route("MPS_LeerDetalleProgramacionesAnioMes")]
        public async Task<IActionResult> MPS_LeerDetalleProgramacionesAnioMes([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerDetalleProgramacionesAnioMes(item), "MPS/MPS_LeerDetalleProgramacionesAnioMes"));
        }

        [HttpPost]
        [Route("MPS_LeerDetalleRespuestasAnio")]
        public async Task<IActionResult> MPS_LeerDetalleRespuestasAnio([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerDetalleRespuestasAnio(item), "MPS/MPS_LeerDetalleRespuestasAnio"));
        }

        [HttpPost]
        [Route("MPS_LeerDetalleRespuestasAnio_36")]
        public async Task<IActionResult> MPS_LeerDetalleRespuestasAnio_36([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_LeerDetalleRespuestasAnio_36(item), "MPS/MPS_LeerDetalleRespuestasAnio_36"));
        }

        [HttpPost]
        [Route("SP_ReporteCumplimientoGuarderias")]
        public async Task<IActionResult> SP_ReporteCumplimientoGuarderias([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.SP_ReporteCumplimientoGuarderias(item), "MPS/SP_ReporteCumplimientoGuarderias"));
        }

        [HttpPost]
        [Route("SP_ReporteCumplimientoPivoteado")]
        public async Task<IActionResult> SP_ReporteCumplimientoPivoteado([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.SP_ReporteCumplimientoPivoteado(item), "MPS/SP_ReporteCumplimientoPivoteado"));
        }

        [HttpPost]
        [Route("SP_ReporteCumplimientoVisitas")]
        public async Task<IActionResult> SP_ReporteCumplimientoVisitas([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.SP_ReporteCumplimientoVisitas(item), "MPS/SP_ReporteCumplimientoVisitas"));
        }

        [HttpPost]
        [Route("SP_ReporteVisitasConMotivo")]
        public async Task<IActionResult> SP_ReporteVisitasConMotivo([FromBody] MPS_FiltroMesAnioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.SP_ReporteVisitasConMotivo(item), "MPS/SP_ReporteVisitasConMotivo"));
        }

        [HttpGet]
        [Route("MPS_ObtenerPreguntas")]
        public async Task<IActionResult> MPS_ObtenerPreguntas()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_ObtenerPreguntas(), "MPS/MPS_ObtenerPreguntas"));
        }

        [HttpGet]
        [Route("MPS_Cuestionario_Listar")]
        public async Task<IActionResult> MPS_Cuestionario_Listar()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_Cuestionario_Listar(), "MPS/MPS_Cuestionario_Listar"));
        }

        [HttpGet]
        [Route("MPS_Cuestionario_PreguntasPorId/{iCveCuestionario:int}")]
        public async Task<IActionResult> MPS_Cuestionario_PreguntasPorId([FromRoute] int iCveCuestionario)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_Cuestionario_PreguntasPorId(iCveCuestionario), "MPS/MPS_Cuestionario_PreguntasPorId"));
        }

        [HttpPost]
        [Route("MPS_Cuestionario_Guardar")]
        public async Task<IActionResult> MPS_Cuestionario_Guardar([FromBody] MPS_CuestionarioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_Cuestionario_Guardar(item), "MPS/MPS_Cuestionario_Guardar"));
        }

        [HttpPut]
        [Route("MPS_Cuestionario_Editar")]
        public async Task<IActionResult> MPS_Cuestionario_Editar([FromBody] MPS_CuestionarioDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _iMPSService.MPS_Cuestionario_Editar(item), "MPS/MPS_Cuestionario_Editar"));
        }

        public class MPS_AsociarPreguntaRequest
        {
            public int iCveCuestionario { get; set; }
            public int iCveRegistroPregunta { get; set; }
            public int iCveTipoRespuesta { get; set; }
        }

        [HttpPost]
        [Route("MPS_Cuestionario_AsociarPregunta")]
        public async Task<IActionResult> MPS_Cuestionario_AsociarPregunta([FromBody] MPS_AsociarPreguntaRequest item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => 
                _iMPSService.MPS_Cuestionario_AsociarPregunta(item.iCveCuestionario, item.iCveRegistroPregunta, item.iCveTipoRespuesta), 
                "MPS/MPS_Cuestionario_AsociarPregunta"));
        }

        public class MPS_DesasociarPreguntaRequest
        {
            public int iCveCuestionario { get; set; }
            public int iCveRegistroPregunta { get; set; }
        }

        [HttpPost]
        [Route("MPS_Cuestionario_DesasociarPregunta")]
        public async Task<IActionResult> MPS_Cuestionario_DesasociarPregunta([FromBody] MPS_DesasociarPreguntaRequest item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => 
                _iMPSService.MPS_Cuestionario_DesasociarPregunta(item.iCveCuestionario, item.iCveRegistroPregunta), 
                "MPS/MPS_Cuestionario_DesasociarPregunta"));
        }
    }
}
