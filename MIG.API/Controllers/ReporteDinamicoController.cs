using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.API.Helpers;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReporteDinamicoController : BaseApiController
    {
        private readonly IReporteDinamicoService _service;

        public ReporteDinamicoController(IReporteDinamicoService service)
        {
            _service = service;
        }

        [HttpGet("ObtenerReportesPorHerramienta")]
        public async Task<IActionResult> ObtenerReportesPorHerramienta([FromQuery] int iCveHerramienta)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ObtenerReportesPorHerramienta(iCveHerramienta), "ReporteDinamico/ObtenerReportesPorHerramienta"));
        }

        [HttpGet("ObtenerDatos")]
        public async Task<IActionResult> ObtenerDatos([FromQuery] string nombreSP, [FromQuery] string cCveDelegacion = null, [FromQuery] DateTime? dFechaInicio = null, [FromQuery] DateTime? dFechaFin = null)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ObtenerDatosReporte(nombreSP, cCveDelegacion, dFechaInicio, dFechaFin), "ReporteDinamico/ObtenerDatos"));
        }

        [HttpGet("ExportarExcel")]
        public async Task<IActionResult> ExportarExcel([FromQuery] string nombreSP, [FromQuery] string cCveDelegacion = null, [FromQuery] DateTime? dFechaInicio = null, [FromQuery] DateTime? dFechaFin = null)
        {
            var bytes = await _service.GenerarExcelReporte(nombreSP, cCveDelegacion, dFechaInicio, dFechaFin);
            string fileName = $"Reporte_{nombreSP}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }
    }
}
