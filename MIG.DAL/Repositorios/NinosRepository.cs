using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class NinosRepository : INinosRepository
    {
        private readonly IDbConnection _dbConnection;

        public NinosRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<VW_NinosUnidadesDTO>> NinosUnidades_Lista(NinosUnidadesDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPrimerApellido", item.cPrimerApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@cSegundoApellido", item.cSegundoApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombre", item.cNombre, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VW_NinosUnidadesDTO>("NinosUnidades_Lista", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> NinosUnidades_Registro(NinosUnidades_Registro_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatEstatusNino", item.iCveCatEstatusNino, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDiagnosticoIngreso", item.cDiagnosticoIngreso, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaIngreso", item.dFechaIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaBaja", item.dFechaBaja, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("NinosUnidades_Registro", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

    }
}
