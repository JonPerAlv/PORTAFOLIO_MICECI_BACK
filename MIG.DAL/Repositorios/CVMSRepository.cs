using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class CVMSRepository : ICVMSRepository
    {
        private readonly IDbConnection _dbConnection;

        public CVMSRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> CVMS_Respuestas_Eliminar(CVMS_Respuestas_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroRespuesta", item.iCveRegistroRespuesta, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Respuestas_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CVMS_AsignacionGuarderias_Leer_Response_DTO>> CVMS_AsignacionGuarderias_Leer(CVMS_AsignacionGuarderias_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_AsignacionGuarderias_Leer_Response_DTO>("CVMS_AsignacionGuarderias_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CVMS_AsignacionGuarderias_Actualizar_Response_DTO>> CVMS_AsignacionGuarderias_Actualizar(CVMS_AsignacionGuarderias_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_AsignacionGuarderias_Actualizar_Response_DTO>("CVMS_AsignacionGuarderias_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<CVMS_AsignacionGuarderias_Eliminar_Response_DTO>> CVMS_AsignacionGuarderias_Eliminar(CVMS_AsignacionGuarderias_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_AsignacionGuarderias_Eliminar_Response_DTO>("CVMS_AsignacionGuarderias_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_GuarderiasAsignadas_Leer(CVMS_GuarderiasAsignadas_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_GuarderiasAsignadas_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CVMS_SemestreActual_Leer_Response_DTO>> CVMS_SemestreActual_Leer()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<CVMS_SemestreActual_Leer_Response_DTO>("CVMS_SemestreActual_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_QuitarGuarderiaAsignada(CVMS_QuitarGuarderiaAsignada_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_QuitarGuarderiaAsignada", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_Respuestas_Actualizar(CVMS_Respuestas_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroRespuesta", item.iCveRegistroRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPregunta", item.iCveRegistroPregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iRespuesta", item.iRespuesta, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Respuestas_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_CalificacionU(CVMS_CalificacionU_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fCalificacion", item.fCalificacion, DbType.Double, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveVersion", item.p_iCveVersion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_CalificacionU", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CVMS_Respuestas_Leer_Response_DTO>> CVMS_Respuestas_Leer(CVMS_Respuestas_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroRespuesta", item.iCveRegistroRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_Respuestas_Leer_Response_DTO>("CVMS_Respuestas_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_Notificacion_Crear(CVMS_Notificacion_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fCalificacion", item.fCalificacion, DbType.Double, ParameterDirection.Input);
            parameters.Add("@cPersonaFisicaRazonSocial", item.cPersonaFisicaRazonSocial, DbType.String, ParameterDirection.Input);
            parameters.Add("@bInstalacionGAS", item.bInstalacionGAS, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPlantaAlta", item.bPlantaAlta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@dFechaAplicacion", item.dFechaAplicacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cFirma", item.cFirma, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaInicioPIPC", item.dFechaInicioPIPC, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinPIPC", item.dFechaFinPIPC, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioDictamenElectrico", item.dFechaInicioDictamenElectrico, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinDictamenElectrico", item.dFechaFinDictamenElectrico, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioDictamenEstructural", item.dFechaInicioDictamenEstructural, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinDiactamenEstructural", item.dFechaFinDiactamenEstructural, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioDictamenGASLP", item.dFechaInicioDictamenGASLP, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinDiactamenGASLP", item.dFechaFinDiactamenGASLP, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Notificacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_Respuestas_Crear(CVMS_Respuestas_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPregunta", item.iCveRegistroPregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iRespuesta", item.iRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaRegistro", item.dFechaRegistro, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Respuestas_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CVMS_Notificacion_Eliminar_Response_DTO>> CVMS_Notificacion_Eliminar(CVMS_Notificacion_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveNotificacion", item.iCveNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_Notificacion_Eliminar_Response_DTO>("CVMS_Notificacion_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_CambiarEstatus(CVMS_CambiarEstatus_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatus", item.p_iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_CambiarEstatus", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<CVMS_Notificacion_Leer_Response_DTO> CVMS_Notificacion_Leer(CVMS_Notificacion_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveNotificacion", item.iCveNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryFirstOrDefaultAsync<CVMS_Notificacion_Leer_Response_DTO>("CVMS_Notificacion_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<bool> CVMS_Notificacion_Guardar(CVMS_Notificacion_Guardar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", item.p_iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cPersonaFisicaRazonSocial", item.p_cPersonaFisicaRazonSocial, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bInstalacionGAS", item.p_bInstalacionGAS, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bPlantaAlta", item.p_bPlantaAlta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaAplicacion", item.p_dFechaAplicacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioPIPC", item.p_dFechaInicioPIPC, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaFinPIPC", item.p_dFechaFinPIPC, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioDictamenElectrico", item.p_dFechaInicioDictamenElectrico, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioDictamenEstructural", item.p_dFechaInicioDictamenEstructural, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioDictamenGASLP", item.p_dFechaInicioDictamenGASLP, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatusCVMS", item.p_iCveEstatusCVMS, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveVersion", item.p_iCveVersion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Notificacion_Guardar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_TipoRespuesta_Actualizar(CVMS_TipoRespuesta_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCatTipoRespuesta", item.iCveCatTipoRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescRespuesta", item.cDescRespuesta, DbType.String, ParameterDirection.Input);
            parameters.Add("@iValor", item.iValor, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bActiva", item.bActiva, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_TipoRespuesta_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_GuarderiasPorAsignar_Leer(CVMS_GuarderiasPorAsignar_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_GuarderiasPorAsignar_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_Respuestas_Guardar(CVMS_Respuestas_Guardar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveRegistroPregunta", item.p_iCveRegistroPregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iRespuesta", item.p_iRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveVersion", item.p_iCveVersion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Respuestas_Guardar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_PreguntasActivasCount(CVMS_PreguntasActivasCount_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveSeccion", item.p_iCveSeccion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_PreguntasActivasCount", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_GuarderiasRegistro_Leer(CVMS_GuarderiasRegistro_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_GuarderiasRegistro_Leer", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_PreguntaDiagnosticoR(CVMS_PreguntaDiagnosticoR_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_PreguntaDiagnosticoR", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_AsignacionActivas(CVMS_AsignacionActivas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUsuario", item.p_iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_AsignacionActivas", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CVMS_AsignacionGuarderias_Crear_Response_DTO>> CVMS_AsignacionGuarderias_Crear(CVMS_AsignacionGuarderias_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaRegistro", item.dFechaRegistro, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_AsignacionGuarderias_Crear_Response_DTO>("CVMS_AsignacionGuarderias_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_Notificacion_Actualizar(CVMS_Notificacion_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveNotificacion", item.iCveNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@fCalificacion", item.fCalificacion, DbType.Double, ParameterDirection.Input);
            parameters.Add("@cPersonaFisicaRazonSocial", item.cPersonaFisicaRazonSocial, DbType.String, ParameterDirection.Input);
            parameters.Add("@bInstalacionGAS", item.bInstalacionGAS, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPlantaAlta", item.bPlantaAlta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@dFechaAplicacion", item.dFechaAplicacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cFirma", item.cFirma, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaInicioPIPC", item.dFechaInicioPIPC, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinPIPC", item.dFechaFinPIPC, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioDictamenElectrico", item.dFechaInicioDictamenElectrico, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinDictamenElectrico", item.dFechaFinDictamenElectrico, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioDictamenEstructural", item.dFechaInicioDictamenEstructural, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinDiactamenEstructural", item.dFechaFinDiactamenEstructural, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaInicioDictamenGASLP", item.dFechaInicioDictamenGASLP, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinDiactamenGASLP", item.dFechaFinDiactamenGASLP, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Notificacion_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_TipoRespuesta_Crear(CVMS_TipoRespuesta_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCatTipoRespuesta", item.iCveCatTipoRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescRespuesta", item.cDescRespuesta, DbType.String, ParameterDirection.Input);
            parameters.Add("@iValor", item.iValor, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bActiva", item.bActiva, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_TipoRespuesta_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_ReporteRegistrosIncumplimientos(CVMS_ReporteRegistrosIncumplimientos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_isemestre", item.p_isemestre, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_ianio", item.p_ianio, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_ReporteRegistrosIncumplimientos", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_TipoRespuesta_Eliminar(CVMS_TipoRespuesta_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCatTipoRespuesta", item.iCveCatTipoRespuesta, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_TipoRespuesta_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_AsignarGuarderia(CVMS_AsignarGuarderia_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveUsuario", item.p_iCveUsuario, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_AsignarGuarderia", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_ReporteIncumplimientos(CVMS_ReporteIncumplimientos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_isemestre", item.p_isemestre, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_ianio", item.p_ianio, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_ReporteIncumplimientos", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CVMS_Registro_Reporte_Response_DTO>> CVMS_Registro_Reporte(CVMS_Registro_Reporte_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_isemestre", item.p_isemestre, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_ianio", item.p_ianio, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_Registro_Reporte_Response_DTO>("CVMS_Registro_Reporte", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_Notificacion_LeerPorPeriodo(CVMS_Notificacion_LeerPorPeriodo_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_Notificacion_LeerPorPeriodo", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }
        public async Task<string> CVMS_Cuestionario_ObtenerActivo(CVMS_Cuestionario_ObtenerActivo_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iSemestre", item.iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>("CVMS_Cuestionario_ObtenerActivo", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<int> CVMS_VersionCuestionario_Clonar(CVMS_VersionCuestionario_Clonar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVersionOrigen", item.iCveVersionOrigen, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iSemestreNuevo", item.iSemestreNuevo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnioNuevo", item.iAnioNuevo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescripcionNueva", item.cDescripcionNueva, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaInicioVigencia", item.dFechaInicioVigencia, DbType.Date, ParameterDirection.Input);
            parameters.Add("@dFechaFinVigencia", item.dFechaFinVigencia, DbType.Date, ParameterDirection.Input);
            
            var result = await _dbConnection.QueryFirstOrDefaultAsync<int>("CVMS_VersionCuestionario_Clonar", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<List<CVMS_VersionCuestionario_Listar_Response_DTO>> CVMS_VersionCuestionario_Listar()
        {
            var result = await _dbConnection.QueryAsync<CVMS_VersionCuestionario_Listar_Response_DTO>("CVMS_VersionCuestionario_Listar", commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_VersionCuestionario_GuardarEsquemas(CVMS_VersionCuestionario_GuardarEsquemas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@EsquemasJSON", item.EsquemasJSON, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_VersionCuestionario_GuardarEsquemas", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> CVMS_VersionPregunta_GuardarOpciones(CVMS_VersionPregunta_GuardarOpciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVersionPregunta", item.iCveVersionPregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@OpcionesJSON", item.OpcionesJSON, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveCatTipoRespuesta", item.iCveCatTipoRespuesta.HasValue ? (object)item.iCveCatTipoRespuesta.Value : DBNull.Value, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("CVMS_VersionPregunta_GuardarOpciones", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<int> CVMS_VersionPregunta_Crear(CVMS_VersionPregunta_Crear_DTO item)
        {
            var sql = @"
                INSERT INTO [dbo].[CVMS_VersionPregunta]
                    (iCveVersion, iCveRegistroPregunta, iCveSubSeccionGeneral, iNumeral, iCveCatTipoRespuesta, iOrden, bObligatoria, bActiva)
                VALUES
                    (@iCveVersion, @iCveRegistroPregunta, @iCveSubSeccionGeneral, @iNumeral, @iCveCatTipoRespuesta, @iOrden, @bObligatoria, 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var parameters = new DynamicParameters();
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPregunta", item.iCveRegistroPregunta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSubSeccionGeneral", item.iCveSubSeccionGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNumeral", item.iNumeral.HasValue ? (object)item.iNumeral.Value : DBNull.Value, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatTipoRespuesta", item.iCveCatTipoRespuesta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iOrden", item.iOrden, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bObligatoria", item.bObligatoria, DbType.Boolean, ParameterDirection.Input);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<int>(sql, parameters);
            return result;
        }

        public async Task<bool> CVMS_VersionCuestionario_Activar(CVMS_VersionCuestionario_Activar_DTO item)
        {
            var sql = @"
                UPDATE [dbo].[CVMS_VersionCuestionario]
                SET bActiva = @bActiva
                WHERE iCveVersion = @iCveVersion;";

            var parameters = new DynamicParameters();
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bActiva", item.bActiva, DbType.Boolean, ParameterDirection.Input);

            await _dbConnection.ExecuteAsync(sql, parameters);
            return true;
        }

        public async Task<List<CVMS_Guarderias_Leer_Response_DTO>> CVMS_Guarderias_Leer(CVMS_Guarderias_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_Guarderias_Leer_Response_DTO>("CVMS_Guarderias_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> CVMS_ReglaNegocio_Guardar(CVMS_ReglaNegocio_Guardar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveReglaNegocio", item.iCveReglaNegocio, DbType.Int32, ParameterDirection.InputOutput);
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescRegla", item.cDescRegla, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPreguntaDisparador", item.iCveRegistroPreguntaDisparador, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cValorDisparador", item.cValorDisparador, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActiva", item.bActiva, DbType.Boolean, ParameterDirection.Input);

            string sqlRule = "";
            if (item.iCveReglaNegocio.HasValue && item.iCveReglaNegocio.Value > 0)
            {
                sqlRule = @"
                    UPDATE [dbo].[CVMS_ReglaNegocio]
                    SET cDescRegla = @cDescRegla,
                        iCveRegistroPreguntaDisparador = @iCveRegistroPreguntaDisparador,
                        cValorDisparador = @cValorDisparador,
                        bActiva = @bActiva
                    WHERE iCveReglaNegocio = @iCveReglaNegocio;";
                await _dbConnection.ExecuteAsync(sqlRule, parameters);
            }
            else
            {
                sqlRule = @"
                    INSERT INTO [dbo].[CVMS_ReglaNegocio] (iCveVersion, cDescRegla, iCveRegistroPreguntaDisparador, cValorDisparador, bActiva)
                    VALUES (@iCveVersion, @cDescRegla, @iCveRegistroPreguntaDisparador, @cValorDisparador, @bActiva);
                    SELECT CAST(SCOPE_IDENTITY() as int);";
                var id = await _dbConnection.QueryFirstOrDefaultAsync<int>(sqlRule, parameters);
                item.iCveReglaNegocio = id;
            }

            if (item.iCveReglaNegocio > 0 && !string.IsNullOrEmpty(item.DetallesJSON))
            {
                await _dbConnection.ExecuteAsync("DELETE FROM [dbo].[CVMS_ReglaNegocioDetalle] WHERE iCveReglaNegocio = @iCveReglaNegocio;", new { iCveReglaNegocio = item.iCveReglaNegocio });

                var details = System.Text.Json.JsonSerializer.Deserialize<List<CVMS_ReglaNegocioDetalle_Item>>(item.DetallesJSON);
                if (details != null && details.Count > 0)
                {
                    foreach (var det in details)
                    {
                        var detParams = new DynamicParameters();
                        detParams.Add("@iCveReglaNegocio", item.iCveReglaNegocio, DbType.Int32, ParameterDirection.Input);
                        detParams.Add("@cTipoBloqueo", det.cTipoBloqueo, DbType.String, ParameterDirection.Input);
                        detParams.Add("@iCveSeccionDestino", det.iCveSeccionDestino, DbType.Int32, ParameterDirection.Input);
                        detParams.Add("@iCveSubSeccionDestino", det.iCveSubSeccionDestino, DbType.Int32, ParameterDirection.Input);
                        detParams.Add("@iCveRegistroPreguntaDestino", det.iCveRegistroPreguntaDestino, DbType.Int32, ParameterDirection.Input);
                        detParams.Add("@iValorRespuestaAuto", det.iValorRespuestaAuto ?? -1, DbType.Int32, ParameterDirection.Input);

                        string sqlDet = @"
                            INSERT INTO [dbo].[CVMS_ReglaNegocioDetalle] (iCveReglaNegocio, cTipoBloqueo, iCveSeccionDestino, iCveSubSeccionDestino, iCveRegistroPreguntaDestino, iValorRespuestaAuto)
                            VALUES (@iCveReglaNegocio, @cTipoBloqueo, @iCveSeccionDestino, @iCveSubSeccionDestino, @iCveRegistroPreguntaDestino, @iValorRespuestaAuto);";
                        await _dbConnection.ExecuteAsync(sqlDet, detParams);
                    }
                }
            }
            return true;
        }

        public async Task<bool> CVMS_ReglaNegocio_Eliminar(CVMS_ReglaNegocio_Eliminar_DTO item)
        {
            await _dbConnection.ExecuteAsync("DELETE FROM [dbo].[CVMS_ReglaNegocioDetalle] WHERE iCveReglaNegocio = @iCveReglaNegocio;", new { iCveReglaNegocio = item.iCveReglaNegocio });
            await _dbConnection.ExecuteAsync("DELETE FROM [dbo].[CVMS_ReglaNegocio] WHERE iCveReglaNegocio = @iCveReglaNegocio;", new { iCveReglaNegocio = item.iCveReglaNegocio });
            return true;
        }

        public async Task<bool> CVMS_VersionSeccion_Guardar(CVMS_VersionSeccion_Guardar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveVersionSeccion", item.iCveVersionSeccion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveVersion", item.iCveVersion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSeccion", item.iCveSeccion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iOrden", item.iOrden, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bActiva", item.bActiva, DbType.Boolean, ParameterDirection.Input);

            string sql = "";
            if (item.iCveVersionSeccion.HasValue && item.iCveVersionSeccion.Value > 0)
            {
                sql = @"
                    UPDATE [dbo].[CVMS_VersionSeccion]
                    SET iOrden = @iOrden,
                        bActiva = @bActiva
                    WHERE iCveVersionSeccion = @iCveVersionSeccion;";
            }
            else
            {
                sql = @"
                    INSERT INTO [dbo].[CVMS_VersionSeccion] (iCveVersion, iCveSeccion, iOrden, bActiva)
                    VALUES (@iCveVersion, @iCveSeccion, @iOrden, @bActiva);";
            }
            await _dbConnection.ExecuteAsync(sql, parameters);
            return true;
        }

        public async Task<CVMS_OOADInicio_Estadisticas_Response_DTO> CVMS_OOADInicio_Estadisticas(CVMS_OOADInicio_Estadisticas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryFirstOrDefaultAsync<CVMS_OOADInicio_Estadisticas_Response_DTO>("CVMS_OOADInicio_Estadisticas", parameters, commandType: CommandType.StoredProcedure);
            return result ?? new CVMS_OOADInicio_Estadisticas_Response_DTO();
        }

        public class CVMS_ReglaNegocioDetalle_Item
        {
            public string cTipoBloqueo { get; set; }
            public int? iCveSeccionDestino { get; set; }
            public int? iCveSubSeccionDestino { get; set; }
            public int? iCveRegistroPreguntaDestino { get; set; }
            public int? iValorRespuestaAuto { get; set; }
        }

        public async Task<IEnumerable<dynamic>> CVMS_ReporteSabana_Horizontal(CVMS_ReporteSabana_Filtros_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iAnio", item.p_iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", item.p_iSemestre, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", string.IsNullOrWhiteSpace(item.p_cCveDelegacion) ? null : item.p_cCveDelegacion.Trim(), DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatus", (item.p_iCveEstatus.HasValue && item.p_iCveEstatus.Value > 0) ? item.p_iCveEstatus.Value : (object)DBNull.Value, DbType.Int32, ParameterDirection.Input);
            return await _dbConnection.QueryAsync("CVMS_ReporteSabana_Horizontal", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 300);
        }

        public async Task<List<CVMS_ReporteSabana_CatalogoPregunta_DTO>> CVMS_ReporteSabana_CatalogoPreguntas(int iAnio, int iSemestre)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iAnio", iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iSemestre", iSemestre, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CVMS_ReporteSabana_CatalogoPregunta_DTO>("CVMS_ReporteSabana_CatalogoPreguntas", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 60);
            return result.ToList();
        }

    }
}
