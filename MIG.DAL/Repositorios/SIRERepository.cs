using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class SIRERepository : ISIRERepository
    {
        private readonly IDbConnection _dbConnection;

        public SIRERepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> SIRE_RegistroFirma_Actualizar(SIRE_RegistroFirma_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirma", item.iCveRegistroFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersonaFirma", item.iCvePersonaFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescLocal", item.cDescLocal, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatusFirma", item.iCveEstatusFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaFirma", item.dFechaFirma, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iNumFirmaGuard", item.iNumFirmaGuard, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoRegistroRiesgo", item.iCveTipoRegistroRiesgo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePeriodo", item.iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIRE_RegistroFirma_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIRE_CorreosNotificacion_Eliminar(SIRE_CorreosNotificacion_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCorreosNotificacion", item.iCveCorreosNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIRE_CorreosNotificacion_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIRE_RegistroFirmaEliminados_Crear(SIRE_RegistroFirmaEliminados_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirma", item.iCveRegistroFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersonaFirma", item.iCvePersonaFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescLocal", item.cDescLocal, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatusFirma", item.iCveEstatusFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaFirma", item.dFechaFirma, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iNumFirmaGuard", item.iNumFirmaGuard, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoRegistroRiesgo", item.iCveTipoRegistroRiesgo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePeriodo", item.iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaEliminacion", item.dFechaEliminacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@SolicitadoPor", item.SolicitadoPor, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIRE_RegistroFirmaEliminados_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIRE_RegistroGeneral_Crear(SIRE_RegistroGeneral_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIRE_RegistroGeneral_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIRE_RegistroEliminado_Eliminar(SIRE_RegistroEliminado_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIRE_RegistroEliminado_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIRE_RegistroFirmaEliminados_Leer_Response_DTO>> SIRE_RegistroFirmaEliminados_Leer(SIRE_RegistroFirmaEliminados_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirma", item.iCveRegistroFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirmaEliminados_Leer_Response_DTO>("SIRE_RegistroFirmaEliminados_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirma_Eliminar_Response_DTO>> SIRE_RegistroFirma_Eliminar(SIRE_RegistroFirma_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirma", item.iCveRegistroFirma, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirma_Eliminar_Response_DTO>("SIRE_RegistroFirma_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Observaciones_Eliminar_Response_DTO>> SIRE_Observaciones_Eliminar(SIRE_Observaciones_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveObservaciones", item.iCveObservaciones, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Observaciones_Eliminar_Response_DTO>("SIRE_Observaciones_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_CorreosNotificacion_Crear_Response_DTO>> SIRE_CorreosNotificacion_Crear(SIRE_CorreosNotificacion_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCorreo", item.cCorreo, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_CorreosNotificacion_Crear_Response_DTO>("SIRE_CorreosNotificacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_sp_GetEstadisticasByDelegacion_Response_DTO>> SIRE_sp_GetEstadisticasByDelegacion(SIRE_sp_GetEstadisticasByDelegacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_sp_GetEstadisticasByDelegacion_Response_DTO>("SIRE_sp_GetEstadisticasByDelegacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirma_Crear_Response_DTO>> SIRE_RegistroFirma_Crear(SIRE_RegistroFirma_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersonaFirma", item.iCvePersonaFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescLocal", item.cDescLocal, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatusFirma", item.iCveEstatusFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaFirma", item.dFechaFirma, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iNumFirmaGuard", item.iNumFirmaGuard, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoRegistroRiesgo", item.iCveTipoRegistroRiesgo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePeriodo", item.iCvePeriodo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cCurpDirectora", item.cCurpDirectora, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreTercerAcreditado", item.cNombreTercerAcreditado, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreDirectora", item.cNombreDirectora, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNumRegistroEspecialista", item.cNumRegistroEspecialista, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirma_Crear_Response_DTO>("SIRE_RegistroFirma_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirmaOOAD_Leer_Response_DTO>> SIRE_RegistroFirmaOOAD_Leer(SIRE_RegistroFirmaOOAD_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirmaOOAD", item.iCveRegistroFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirmaOOAD_Leer_Response_DTO>("SIRE_RegistroFirmaOOAD_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirmaOOAD_Eliminar_Response_DTO>> SIRE_RegistroFirmaOOAD_Eliminar(SIRE_RegistroFirmaOOAD_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirmaOOAD", item.iCveRegistroFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirmaOOAD_Eliminar_Response_DTO>("SIRE_RegistroFirmaOOAD_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirmaOOAD_Crear_Response_DTO>> SIRE_RegistroFirmaOOAD_Crear(SIRE_RegistroFirmaOOAD_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersonaFirmaOOAD", item.iCvePersonaFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNumFirmaOOADGuard", item.iNumFirmaOOADGuard, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNumFirmaOOAD", item.iNumFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaFirmaOOAD", item.dFechaFirmaOOAD, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cFirma", item.cFirma, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirmaOOAD_Crear_Response_DTO>("SIRE_RegistroFirmaOOAD_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirma_Leer_Response_DTO>> SIRE_RegistroFirma_Leer(SIRE_RegistroFirma_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirma", item.iCveRegistroFirma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirma_Leer_Response_DTO>("SIRE_RegistroFirma_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroEliminado_Crear_Response_DTO>> SIRE_RegistroEliminado_Crear(SIRE_RegistroEliminado_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatTipoRiesgo", item.iCveCatTipoRiesgo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cLatitud", item.cLatitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cLongitud", item.cLongitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDescLocal", item.cDescLocal, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fDistanciaGuarderia", item.fDistanciaGuarderia, DbType.Double, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@fDistanciaReal", item.fDistanciaReal, DbType.Double, ParameterDirection.Input);
            parameters.Add("@bRiesgoAlto", item.bRiesgoAlto, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@dFechaEliminacion", item.dFechaEliminacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@SolicitadoPor", item.SolicitadoPor, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroEliminado_Crear_Response_DTO>("SIRE_RegistroEliminado_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroEliminado_Leer_Response_DTO>> SIRE_RegistroEliminado_Leer(SIRE_RegistroEliminado_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroEliminado_Leer_Response_DTO>("SIRE_RegistroEliminado_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroGeneral_Eliminar_Response_DTO>> SIRE_RegistroGeneral_Eliminar(SIRE_RegistroGeneral_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroGeneral_Eliminar_Response_DTO>("SIRE_RegistroGeneral_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Observaciones_Leer_Response_DTO>> SIRE_Observaciones_Leer(SIRE_Observaciones_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveObservaciones", item.iCveObservaciones, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Observaciones_Leer_Response_DTO>("SIRE_Observaciones_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_CorreosNotificacion_Leer_Response_DTO>> SIRE_CorreosNotificacion_Leer(SIRE_CorreosNotificacion_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCorreosNotificacion", item.iCveCorreosNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivos", item.bActivos, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_CorreosNotificacion_Leer_Response_DTO>("SIRE_CorreosNotificacion_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_sp_GetRegistrosCompletosByUnidad_Response_DTO>> SIRE_sp_GetRegistrosCompletosByUnidad(SIRE_sp_GetRegistrosCompletosByUnidad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_sp_GetRegistrosCompletosByUnidad_Response_DTO>("SIRE_sp_GetRegistrosCompletosByUnidad", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroGeneral_Actualizar_Response_DTO>> SIRE_RegistroGeneral_Actualizar(SIRE_RegistroGeneral_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroGeneral_Actualizar_Response_DTO>("SIRE_RegistroGeneral_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroGeneral_Leer_Response_DTO>> SIRE_RegistroGeneral_Leer(SIRE_RegistroGeneral_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroGeneral_Leer_Response_DTO>("SIRE_RegistroGeneral_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Registro_Eliminar_Response_DTO>> SIRE_Registro_Eliminar(SIRE_Registro_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Registro_Eliminar_Response_DTO>("SIRE_Registro_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Registro_Actualizar_Response_DTO>> SIRE_Registro_Actualizar(SIRE_Registro_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatTipoRiesgo", item.iCveCatTipoRiesgo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cLatitud", item.cLatitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cLongitud", item.cLongitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDescLocal", item.cDescLocal, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fDistanciaGuarderia", item.fDistanciaGuarderia, DbType.Double, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@fDistanciaReal", item.fDistanciaReal, DbType.Double, ParameterDirection.Input);
            parameters.Add("@bRiesgoAlto", item.bRiesgoAlto, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cAccionesMitigacion", item.cAccionesMitigacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Registro_Actualizar_Response_DTO>("SIRE_Registro_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirmaOOAD_Actualizar_Response_DTO>> SIRE_RegistroFirmaOOAD_Actualizar(SIRE_RegistroFirmaOOAD_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirmaOOAD", item.iCveRegistroFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePersonaFirmaOOAD", item.iCvePersonaFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNumFirmaOOADGuard", item.iNumFirmaOOADGuard, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNumFirmaOOAD", item.iNumFirmaOOAD, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaFirmaOOAD", item.dFechaFirmaOOAD, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cFirma", item.cFirma, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirmaOOAD_Actualizar_Response_DTO>("SIRE_RegistroFirmaOOAD_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Registro_Crear_Response_DTO>> SIRE_Registro_Crear(SIRE_Registro_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatTipoRiesgo", item.iCveCatTipoRiesgo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cLatitud", item.cLatitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cLongitud", item.cLongitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDescLocal", item.cDescLocal, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fDistanciaGuarderia", item.fDistanciaGuarderia, DbType.Double, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@fDistanciaReal", item.fDistanciaReal, DbType.Double, ParameterDirection.Input);
            parameters.Add("@bRiesgoAlto", item.bRiesgoAlto, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cAccionesMitigacion", item.cAccionesMitigacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Registro_Crear_Response_DTO>("SIRE_Registro_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_sp_GetRegistroDetalle_Response_DTO>> SIRE_sp_GetRegistroDetalle(SIRE_sp_GetRegistroDetalle_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_sp_GetRegistroDetalle_Response_DTO>("SIRE_sp_GetRegistroDetalle", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Observaciones_Actualizar_Response_DTO>> SIRE_Observaciones_Actualizar(SIRE_Observaciones_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveObservaciones", item.iCveObservaciones, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cObservacion", item.cObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveTipoObservador", item.iCveTipoObservador, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaUltimaActualizacion", item.dFechaUltimaActualizacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Observaciones_Actualizar_Response_DTO>("SIRE_Observaciones_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_RegistroFirmaEliminados_Eliminar_Response_DTO>> SIRE_RegistroFirmaEliminados_Eliminar(SIRE_RegistroFirmaEliminados_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroFirma", item.iCveRegistroFirma, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_RegistroFirmaEliminados_Eliminar_Response_DTO>("SIRE_RegistroFirmaEliminados_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Observaciones_Crear_Response_DTO>> SIRE_Observaciones_Crear(SIRE_Observaciones_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveObservaciones", item.iCveObservaciones, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cObservacion", item.cObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveTipoObservador", item.iCveTipoObservador, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaRegistro", item.dFechaRegistro, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaUltimaActualizacion", item.dFechaUltimaActualizacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Observaciones_Crear_Response_DTO>("SIRE_Observaciones_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_Registro_Leer_Response_DTO>> SIRE_Registro_Leer(SIRE_Registro_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_Registro_Leer_Response_DTO>("SIRE_Registro_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_CorreosNotificacion_Actualizar_Response_DTO>> SIRE_CorreosNotificacion_Actualizar(SIRE_CorreosNotificacion_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCorreosNotificacion", item.iCveCorreosNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCorreo", item.cCorreo, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIRE_CorreosNotificacion_Actualizar_Response_DTO>("SIRE_CorreosNotificacion_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIRE_sp_GetRiesgosSupervision_Response_DTO>> SIRE_sp_GetRiesgosSupervision(SIRE_sp_GetRiesgosSupervision_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            
            var result = await _dbConnection.QueryAsync<SIRE_sp_GetRiesgosSupervision_Response_DTO>(
                "SIRE_sp_GetRiesgosSupervision", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        public async Task<List<SIRE_sp_GetRiesgosCercanos_Response_DTO>> SIRE_sp_GetRiesgosCercanos(SIRE_sp_GetRiesgosCercanos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cLatitud", item.cLatitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@cLongitud", item.cLongitud, DbType.String, ParameterDirection.Input);
            parameters.Add("@fDistanciaMetros", item.fDistanciaMetros, DbType.Double, ParameterDirection.Input);

            var result = await _dbConnection.QueryAsync<SIRE_sp_GetRiesgosCercanos_Response_DTO>(
                "SIRE_sp_GetRiesgosCercanos", 
                parameters, 
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        public async Task<List<SIRE_Dashboard_Response_DTO>> SIRE_GetDashboardCumplimiento(string cCveDelegacion)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", string.IsNullOrEmpty(cCveDelegacion) ? null : cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);

            var result = await _dbConnection.QueryAsync<SIRE_Dashboard_Response_DTO>(
                "SIRE_Dashboard_GetCumplimiento",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
