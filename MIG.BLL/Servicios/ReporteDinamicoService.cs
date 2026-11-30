using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;

namespace MIG.BLL.Servicios
{
    public class ReporteDinamicoService : IReporteDinamicoService
    {
        private readonly IReporteDinamicoRepository _repository;

        public ReporteDinamicoService(IReporteDinamicoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<dynamic>> ObtenerReportesPorHerramienta(int iCveHerramienta)
        {
            return await _repository.ObtenerReportesPorHerramienta(iCveHerramienta);
        }

        public async Task<IEnumerable<dynamic>> ObtenerDatosReporte(string nombreSP, string cCveDelegacion = null, DateTime? dFechaInicio = null, DateTime? dFechaFin = null)
        {
            if (string.IsNullOrWhiteSpace(nombreSP) || !await _repository.EsReportePermitido(nombreSP.Trim()))
            {
                throw new InvalidOperationException("El reporte solicitado no existe o no se encuentra activo.");
            }

            return await _repository.EjecutarReporteSP(nombreSP.Trim(), cCveDelegacion, dFechaInicio, dFechaFin);
        }

        public async Task<byte[]> GenerarExcelReporte(string nombreSP, string cCveDelegacion = null, DateTime? dFechaInicio = null, DateTime? dFechaFin = null)
        {
            if (string.IsNullOrWhiteSpace(nombreSP) || !await _repository.EsReportePermitido(nombreSP.Trim()))
            {
                throw new InvalidOperationException("El reporte solicitado no existe o no se encuentra activo.");
            }

            var data = await _repository.EjecutarReporteSP(nombreSP.Trim(), cCveDelegacion, dFechaInicio, dFechaFin);
            var list = data.ToList();

            var sb = new StringBuilder();

            if (list.Count > 0)
            {
                // Extraer encabezados dinámicamente desde las propiedades del primer objeto devuelto por el SP
                IDictionary<string, object> primerRegistro = (IDictionary<string, object>)list[0];
                var columnas = primerRegistro.Keys.ToList();

                // 1. Escribir Encabezados (Nombres de las columnas del Stored Procedure)
                sb.AppendLine(string.Join(",", columnas.Select(c => $"\"{c.Replace("\"", "\"\"")}\"")));

                // 2. Escribir Filas de Datos
                foreach (var item in list)
                {
                    var registro = (IDictionary<string, object>)item;
                    var valores = columnas.Select(col => {
                        var val = registro.ContainsKey(col) ? registro[col] : "";
                        var valStr = val == null ? "" : val.ToString();
                        return $"\"{valStr.Replace("\"", "\"\"")}\"";
                    });

                    sb.AppendLine(string.Join(",", valores));
                }
            }
            else
            {
                sb.AppendLine("Sin datos disponibles para este reporte.");
            }

            // Retornar en encoding UTF8 con BOM para ser abierto en Excel directamente
            var encoding = Encoding.UTF8;
            var preamble = encoding.GetPreamble();
            var contentBytes = encoding.GetBytes(sb.ToString());

            var resultBytes = new byte[preamble.Length + contentBytes.Length];
            Buffer.BlockCopy(preamble, 0, resultBytes, 0, preamble.Length);
            Buffer.BlockCopy(contentBytes, 0, resultBytes, preamble.Length, contentBytes.Length);

            return resultBytes;
        }
    }
}
