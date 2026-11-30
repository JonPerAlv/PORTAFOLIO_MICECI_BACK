using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace MIG.DAL.Repositorios
{
    public class RUNRepository : IRUNRepository
    {
        private readonly IDbConnection _dbConnection;

        public RUNRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> RUN_CapacidadUnidad_EliminarTodo(RUN_CapacidadUnidad_EliminarTodo_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RUN_CapacidadUnidad_EliminarTodo", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RUN_Capacidad_LeerPorDelegacion_Response_DTO>> RUN_Capacidad_LeerPorDelegacion(RUN_Capacidad_LeerPorDelegacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_Capacidad_LeerPorDelegacion_Response_DTO>("RUN_Capacidad_LeerPorDelegacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RUN_PreparaInformacion()
        {
            var parameters = new DynamicParameters();
            await _dbConnection.ExecuteAsync("RUN_PreparaInformacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RUN_CapacidadxSala_Actualizar_Response_DTO>> RUN_CapacidadxSala_Actualizar(RUN_CapacidadxSala_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInstalada", item.iCapacidadInstalada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInscripcion", item.iCapacidadInscripcion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadxSala_Actualizar_Response_DTO>("RUN_CapacidadxSala_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadSala_Eliminar_Response_DTO>> RUN_CapacidadSala_Eliminar(RUN_CapacidadSala_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadSala_Eliminar_Response_DTO>("RUN_CapacidadSala_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadSala_Crear_Response_DTO>> RUN_CapacidadSala_Crear(RUN_CapacidadSala_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInstalada", item.iCapacidadInstalada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInscripcion", item.iCapacidadInscripcion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadSala_Crear_Response_DTO>("RUN_CapacidadSala_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_Capacidad_LeerPorUnidad_Response_DTO>> RUN_Capacidad_LeerPorUnidad(RUN_Capacidad_LeerPorUnidad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_Capacidad_LeerPorUnidad_Response_DTO>("RUN_Capacidad_LeerPorUnidad", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_Capacidad_LeerLista_Response_DTO>> RUN_Capacidad_LeerLista()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<RUN_Capacidad_LeerLista_Response_DTO>("RUN_Capacidad_LeerLista", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadxSala_Eliminar_Response_DTO>> RUN_CapacidadxSala_Eliminar(RUN_CapacidadxSala_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadxSala_Eliminar_Response_DTO>("RUN_CapacidadxSala_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_RptListaGuarderiasCercanas_Response_DTO>> RUN_RptListaGuarderiasCercanas(RUN_RptListaGuarderiasCercanas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_nCveUnica", item.p_nCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_dDistancia", item.p_dDistancia, DbType.Double, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_RptListaGuarderiasCercanas_Response_DTO>("RUN_RptListaGuarderiasCercanas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadxSala_Leer_Response_DTO>> RUN_CapacidadxSala_Leer(RUN_CapacidadxSala_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadxSala_Leer_Response_DTO>("RUN_CapacidadxSala_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadSala_Leer_Response_DTO>> RUN_CapacidadSala_Leer(RUN_CapacidadSala_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadSala_Leer_Response_DTO>("RUN_CapacidadSala_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_RptListaGuarderiasCercanas_Response_DTO>> RUN_RptListaGuarderiasCercanasUbicacionFija(RUN_RptListaGuarderiasCercanasUbicacionFija_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_Lat1", item.p_Lat1, DbType.Double, ParameterDirection.Input);
            parameters.Add("@p_Lon1", item.p_Lon1, DbType.Double, ParameterDirection.Input);
            parameters.Add("@p_dDistancia", item.p_dDistancia, DbType.Double, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_RptListaGuarderiasCercanas_Response_DTO>("RUN_RptListaGuarderiasCercanasUbicacionFija", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadxSala_Crear_Response_DTO>> RUN_CapacidadxSala_Crear(RUN_CapacidadxSala_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInstalada", item.iCapacidadInstalada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInscripcion", item.iCapacidadInscripcion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadxSala_Crear_Response_DTO>("RUN_CapacidadxSala_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_CapacidadSala_Actualizar_Response_DTO>> RUN_CapacidadSala_Actualizar(RUN_CapacidadSala_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInstalada", item.iCapacidadInstalada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCapacidadInscripcion", item.iCapacidadInscripcion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_CapacidadSala_Actualizar_Response_DTO>("RUN_CapacidadSala_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RUN_MigraCapacidad_Cargar(List<RUN_MigraCapacidadDTO> lista)
        {
            await _dbConnection.ExecuteAsync("TRUNCATE TABLE [dbo].[RUN_MigraCapacidad]");

            if (lista != null && lista.Count > 0)
            {
                var dt = new DataTable();
                for (int c = 1; c <= 23; c++)
                {
                    dt.Columns.Add($"F{c}", typeof(string));
                }

                foreach (var item in lista)
                {
                    dt.Rows.Add(
                        item.F1, item.F2, item.F3, item.F4, item.F5,
                        item.F6, item.F7, item.F8, item.F9, item.F10,
                        item.F11, item.F12, item.F13, item.F14, item.F15,
                        item.F16, item.F17, item.F18, item.F19, item.F20,
                        item.F21, item.F22, item.F23
                    );
                }

                if (_dbConnection is SqlConnection sqlConn)
                {
                    if (sqlConn.State != ConnectionState.Open) await sqlConn.OpenAsync();
                    using (var bulkCopy = new SqlBulkCopy(sqlConn))
                    {
                        bulkCopy.DestinationTableName = "[dbo].[RUN_MigraCapacidad]";
                        bulkCopy.BulkCopyTimeout = 120;
                        await bulkCopy.WriteToServerAsync(dt);
                    }
                }
                else
                {
                    var connStr = _dbConnection.ConnectionString;
                    using (var sqlConn2 = new SqlConnection(connStr))
                    {
                        await sqlConn2.OpenAsync();
                        using (var bulkCopy = new SqlBulkCopy(sqlConn2))
                        {
                            bulkCopy.DestinationTableName = "[dbo].[RUN_MigraCapacidad]";
                            bulkCopy.BulkCopyTimeout = 120;
                            await bulkCopy.WriteToServerAsync(dt);
                        }
                    }
                }

                try
                {
                    await _dbConnection.ExecuteAsync("RUN_PreparaInformacion", commandType: CommandType.StoredProcedure);
                }
                catch { }
            }
            return true;
        }

        public async Task<List<RUN_RptListaReubicarMenores_Response_DTO>> RUN_RptListaReubicarMenores(RUN_RptListaReubicarMenores_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iDistancia", item.iDistancia, DbType.Double, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_RptListaReubicarMenores_Response_DTO>("RUN_RptListaReubicarMenores_CveUnica_4Salas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RUN_RptListaReubicarMenores_Response_DTO>> RUN_RptListaReubicarMenores_LatLon(RUN_RptListaReubicarMenores_LatLon_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_Lat1", item.nLatitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@p_Lon1", item.nLongitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@p_dDistancia", item.iDistancia, DbType.Double, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RUN_RptListaReubicarMenores_Response_DTO>("RUN_RptListaReubicarMenores_LatLon_4Salas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

    }
}
