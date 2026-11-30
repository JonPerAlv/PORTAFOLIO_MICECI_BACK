using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IReporteDinamicoRepository
    {
        Task<IEnumerable<dynamic>> ObtenerReportesPorHerramienta(int iCveHerramienta);
        Task<IEnumerable<dynamic>> EjecutarReporteSP(string nombreSP, string cCveDelegacion = null, DateTime? dFechaInicio = null, DateTime? dFechaFin = null);
        Task<bool> EsReportePermitido(string nombreSP);
    }
}
