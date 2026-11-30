using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class VACRepository : IVACRepository
    {
        private readonly IDbConnection _dbConnection;

        public VACRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> VAC_VacunaAplicada_Eliminar(VAC_VacunaAplicada_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVacuna", item.iCveVacuna, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("VAC_VacunaAplicada_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<VAC_VacunaAplicada_Leer_Response_DTO>> VAC_VacunaAplicada_Leer(VAC_VacunaAplicada_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVacuna", item.iCveVacuna, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersona", item.iCvePersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEnfermedad", item.iCveEnfermedad, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VAC_VacunaAplicada_Leer_Response_DTO>("VAC_VacunaAplicada_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<VAC_VacunaAplicada_Crear_Response_DTO>> VAC_VacunaAplicada_Crear(VAC_VacunaAplicada_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVacuna", item.iCveVacuna, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersona", item.iCvePersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEnfermedad", item.iCveEnfermedad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveReactivo", item.iCveReactivo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaAplicacion", item.dFechaAplicacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cObservaciones", item.cObservaciones, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VAC_VacunaAplicada_Crear_Response_DTO>("VAC_VacunaAplicada_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> VAC_VacunaAplicada_Actualizar(VAC_VacunaAplicada_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVacuna", item.iCveVacuna, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEnfermedad", item.iCveEnfermedad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveReactivo", item.iCveReactivo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaAplicacion", item.dFechaAplicacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cObservaciones", item.cObservaciones, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("VAC_VacunaAplicada_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> VAC_JustificacionNoVacuna_Eliminar(VAC_JustificacionNoVacuna_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveJustificacion", item.iCveJustificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("VAC_JustificacionNoVacuna_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> VAC_JustificacionNoVacuna_Actualizar(VAC_JustificacionNoVacuna_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveJustificacion", item.iCveJustificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEnfermedad", item.iCveEnfermedad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveMotivo", item.iCveMotivo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cMotivoOtro", item.cMotivoOtro, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("VAC_JustificacionNoVacuna_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<VAC_JustificacionNoVacuna_Crear_Response_DTO>> VAC_JustificacionNoVacuna_Crear(VAC_JustificacionNoVacuna_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveJustificacion", item.iCveJustificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersona", item.iCvePersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEnfermedad", item.iCveEnfermedad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveMotivo", item.iCveMotivo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cMotivoOtro", item.cMotivoOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VAC_JustificacionNoVacuna_Crear_Response_DTO>("VAC_JustificacionNoVacuna_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<VAC_JustificacionNoVacuna_Leer_Response_DTO>> VAC_JustificacionNoVacuna_Leer(VAC_JustificacionNoVacuna_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveJustificacion", item.iCveJustificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersona", item.iCvePersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEnfermedad", item.iCveEnfermedad, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VAC_JustificacionNoVacuna_Leer_Response_DTO>("VAC_JustificacionNoVacuna_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompleto(FiltroCumplimientoDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);

            return await _dbConnection.QueryAsync("sp_VerificarCumplimientoVacunacionCompleto", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
        }

        public async Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompletoOOAD(FiltroCumplimientoDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);

            return await _dbConnection.QueryAsync("sp_VerificarCumplimientoVacunacionCompletoOOAD", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
        }

        public async Task<IEnumerable<dynamic>> VerificarCumplimientoVacunacionCompletoOOAD_Guard(FiltroCumplimientoDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);

            return await _dbConnection.QueryAsync("sp_VerificarCumplimientoVacunacionCompletoOOAD_Guard", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
        }
    }
}
