using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class NotificacionRepository : INotificacionRepository
    {
        private readonly IDbConnection _dbConnection;

        public NotificacionRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<MIG_NotificacionDTO>> ObtenerActivasPorUsuario(int usuarioId, int rolId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", usuarioId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRol", rolId, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryAsync<MIG_NotificacionDTO>(
                "SP_MIG_NOTIFICACIONES_ObtenerActivasPorUsuario",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }

        public async Task<bool> MarcarLeida(int notificacionId, int usuarioId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveNotificacion", notificacionId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", usuarioId, DbType.Int32, ParameterDirection.Input);

            await _dbConnection.ExecuteAsync(
                "SP_MIG_NOTIFICACIONES_MarcarLeida",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return true;
        }

        public async Task<int> Crear(MIG_NotificacionCrearDTO dto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cTitulo", dto.cTitulo, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMensaje", dto.cMensaje, DbType.String, ParameterDirection.Input);
            parameters.Add("@cTipoNotificacion", dto.cTipoNotificacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNivelPrioridad", dto.cNivelPrioridad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cTipoAuditorio", dto.cTipoAuditorio, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveRolDestino", dto.iCveRolDestino, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioDestino", dto.iCveUsuarioDestino, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaInicio", dto.dFechaInicio, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFin", dto.dFechaFin, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@bRequiereConfirmacion", dto.bRequiereConfirmacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioCrea", dto.iCveUsuarioCrea, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<int>(
                "SP_MIG_NOTIFICACIONES_Crear",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<List<MIG_NotificacionDTO>> ObtenerHistorialAdmin()
        {
            var result = await _dbConnection.QueryAsync<MIG_NotificacionDTO>(
                "SP_MIG_NOTIFICACIONES_ObtenerHistorialAdmin",
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }

        public async Task<List<MIG_CatRolDTO>> ObtenerRolesActivos()
        {
            var result = await _dbConnection.QueryAsync<MIG_CatRolDTO>(
                "SP_MIG_CatRol_ObtenerActivos",
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }

        public async Task<bool> Desactivar(int notificacionId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveNotificacion", notificacionId, DbType.Int32, ParameterDirection.Input);

            await _dbConnection.ExecuteAsync(
                "SP_MIG_NOTIFICACIONES_Desactivar",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return true;
        }
    }
}
