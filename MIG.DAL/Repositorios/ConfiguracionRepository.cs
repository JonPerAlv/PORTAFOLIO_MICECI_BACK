using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Data;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class ConfiguracionRepository : IConfiguracionRepository
    {
        private readonly IDbConnection _dbConnection;

        public ConfiguracionRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<MIG_ConfiguracionGeneralDTO?> ObtenerPorClave(string clave)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cClaveConfiguracion", clave, DbType.String, ParameterDirection.Input);

            return await _dbConnection.QueryFirstOrDefaultAsync<MIG_ConfiguracionGeneralDTO>(
                "SP_MIG_CONFIGURACION_ObtenerPorClave",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> Actualizar(string clave, string valor, bool activo)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cClaveConfiguracion", clave, DbType.String, ParameterDirection.Input);
            parameters.Add("@cValorConfiguracion", valor, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", activo, DbType.Boolean, ParameterDirection.Input);

            await _dbConnection.ExecuteAsync(
                "SP_MIG_CONFIGURACION_Actualizar",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return true;
        }
    }
}
