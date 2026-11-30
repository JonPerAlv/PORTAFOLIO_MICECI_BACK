using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Dapper;
using MIG.DAL.Repositorios.Contrato;

namespace MIG.DAL.Repositorios
{
    public class ReporteDinamicoRepository : IReporteDinamicoRepository
    {
        private readonly IDbConnection _dbConnection;
        private static readonly Regex SpNamePattern = new Regex(@"^[a-zA-Z0-9_]+$", RegexOptions.Compiled);

        public ReporteDinamicoRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<dynamic>> ObtenerReportesPorHerramienta(int iCveHerramienta)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveHerramienta", iCveHerramienta, DbType.Int32, ParameterDirection.Input);
            return await _dbConnection.QueryAsync("SP_MIG_Reportes_ObtenerPorHerramienta", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<bool> EsReportePermitido(string nombreSP)
        {
            if (string.IsNullOrWhiteSpace(nombreSP) || !SpNamePattern.IsMatch(nombreSP))
                return false;

            const string sql = "SELECT COUNT(1) FROM MIG_CatReporte WHERE cNombreSP = @nombreSP AND bActivo = 1";
            var count = await _dbConnection.ExecuteScalarAsync<int>(sql, new { nombreSP });
            return count > 0;
        }

        public async Task<IEnumerable<dynamic>> EjecutarReporteSP(string nombreSP, string cCveDelegacion = null, DateTime? dFechaInicio = null, DateTime? dFechaFin = null)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", string.IsNullOrWhiteSpace(cCveDelegacion) ? null : cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaInicio", dFechaInicio, DbType.Date, ParameterDirection.Input);
            parameters.Add("@dFechaFin", dFechaFin, DbType.Date, ParameterDirection.Input);

            return await _dbConnection.QueryAsync(nombreSP, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
        }
    }
}
