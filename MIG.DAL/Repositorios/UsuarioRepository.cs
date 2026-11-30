using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDbConnection _dbConnection;

        public UsuarioRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> Usuarios_CambiarPassword(Usuarios_CambiarPassword_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cPasswordActual", item.cPasswordActual, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPasswordNuevo", item.cPasswordNuevo, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("Usuarios_CambiarPassword", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Usuarios_ResetPasswordAdmin(Usuarios_ResetPasswordAdmin_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cPasswordNuevo", item.cPasswordNuevo, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioAdmin", item.iCveUsuarioAdmin, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("Usuarios_ResetPasswordAdmin", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

    }
}
