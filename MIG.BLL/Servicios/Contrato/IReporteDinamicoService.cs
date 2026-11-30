using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface IReporteDinamicoService
    {
        Task<IEnumerable<dynamic>> ObtenerReportesPorHerramienta(int iCveHerramienta);
        Task<IEnumerable<dynamic>> ObtenerDatosReporte(string nombreSP, string cCveDelegacion = null, DateTime? dFechaInicio = null, DateTime? dFechaFin = null);
        Task<byte[]> GenerarExcelReporte(string nombreSP, string cCveDelegacion = null, DateTime? dFechaInicio = null, DateTime? dFechaFin = null);
    }
}
