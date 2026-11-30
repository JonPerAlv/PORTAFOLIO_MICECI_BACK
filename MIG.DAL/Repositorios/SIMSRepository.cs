using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class SIMSRepository : ISIMSRepository
    {
        private readonly IDbConnection _dbConnection;

        public SIMSRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> SIMS_AlarmasGuard_Actualizar(SIMS_AlarmasGuard_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaProgramadosMes", item.iAlarmaProgramadosMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaProgramadosAnio", item.iAlarmaProgramadosAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaRealizadosMes", item.iAlarmaRealizadosMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaRealizadosAnio", item.iAlarmaRealizadosAnio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_AlarmasGuard_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionBrigadasParticiparon_Eliminar(SIMS_EjecucionBrigadasParticiparon_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionBrigadasParticiparon", item.iCveSIMS_EjecucionBrigadasParticiparon, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionBrigadasParticiparon_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionEquipoUsado_Eliminar(SIMS_EjecucionEquipoUsado_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoUsado", item.iCveSIMS_EjecucionEquipoUsado, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionEquipoUsado_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_ListaEventosGeneralOOAD_Leer_Response_DTO>> SIMS_ListaEventosGeneralOOAD_Leer(SIMS_ListaEventosGeneralOOAD_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosGeneralOOAD_Leer_Response_DTO>("SIMS_ListaEventosGeneralOOAD_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_AlarmasGuard_Crear_Response_DTO>> SIMS_AlarmasGuard_Crear(SIMS_AlarmasGuard_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaProgramadosMes", item.iAlarmaProgramadosMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaProgramadosAnio", item.iAlarmaProgramadosAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaRealizadosMes", item.iAlarmaRealizadosMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaRealizadosAnio", item.iAlarmaRealizadosAnio, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_AlarmasGuard_Crear_Response_DTO>("SIMS_AlarmasGuard_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_DatosSimulacro_Leer_Response_DTO>> SIMS_DatosSimulacro_Leer(SIMS_DatosSimulacro_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatoSimilacro", item.iCveSIMS_DatoSimilacro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_DatosSimulacro_Leer_Response_DTO>("SIMS_DatosSimulacro_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_DatosSimulacroGabinete_Crear_Response_DTO>> SIMS_DatosSimulacroGabinete_Crear(SIMS_DatosSimulacroGabinete_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatosSimulacroGabinete", item.iCveSIMS_DatosSimulacroGabinete, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatSimulacroGabinete", item.iCveSIMS_CatSimulacroGabinete, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_DatosSimulacroGabinete_Crear_Response_DTO>("SIMS_DatosSimulacroGabinete_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionInstitucionApoyo_Eliminar(SIMS_EjecucionInstitucionApoyo_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionInstitucionApoyo", item.iCveSIMS_EjecucionInstitucionApoyo, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionInstitucionApoyo_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<dynamic>> SIMS_DatosSimulacroGabinete_Leer(SIMS_DatosSimulacroGabinete_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatSimulacroGabinete", item.iCveSIMS_CatSimulacroGabinete, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync("SIMS_DatosSimulacroGabinete_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_General_Leer_Response_DTO>> SIMS_General_Leer(SIMS_General_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_General_Leer_Response_DTO>("SIMS_General_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar(SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoInstalado_Senalizado", item.iCveSIMS_EjecucionEquipoInstalado_Senalizado, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionPersonalEvacuado_Actualizar(SIMS_EjecucionPersonalEvacuado_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionPersonalEvacuado", item.iCveSIMS_EjecucionPersonalEvacuado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatPersonalEvacuado", item.iCveSIMS_CatPersonalEvacuado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iValor", item.iValor, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionPersonalEvacuado_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionInstitucionApoyo_Actualizar(SIMS_EjecucionInstitucionApoyo_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionInstitucionApoyo", item.iCveSIMS_EjecucionInstitucionApoyo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatInstitucionApoyo", item.iCveSIMS_CatInstitucionApoyo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionInstitucionApoyo_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_EjecucionInstitucionApoyo_Leer_Response_DTO>> SIMS_EjecucionInstitucionApoyo_Leer(SIMS_EjecucionInstitucionApoyo_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionInstitucionApoyo", item.iCveSIMS_EjecucionInstitucionApoyo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionInstitucionApoyo_Leer_Response_DTO>("SIMS_EjecucionInstitucionApoyo_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_DatosSimulacro_Eliminar(SIMS_DatosSimulacro_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatoSimilacro", item.iCveSIMS_DatoSimilacro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_DatosSimulacro_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_AlarmasOOAD_Verificacion(SIMS_AlarmasOOAD_Verificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iMes", item.iMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_AlarmasOOAD_Verificacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_EjecucionParticipantesAutoridades_Crear_Response_DTO>> SIMS_EjecucionParticipantesAutoridades_Crear(SIMS_EjecucionParticipantesAutoridades_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionParticipantesAutoridades", item.iCveSIMS_EjecucionParticipantesAutoridades, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatParticipantesAutoridades", item.iCveSIMS_CatParticipantesAutoridades, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionParticipantesAutoridades_Crear_Response_DTO>("SIMS_EjecucionParticipantesAutoridades_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_sp_GetSimulacrosByDelegacion_Response_DTO>> SIMS_sp_GetSimulacrosByDelegacion(SIMS_sp_GetSimulacrosByDelegacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_sp_GetSimulacrosByDelegacion_Response_DTO>("SIMS_sp_GetSimulacrosByDelegacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionBrigadasParticiparon_Leer_Response_DTO>> SIMS_EjecucionBrigadasParticiparon_Leer(SIMS_EjecucionBrigadasParticiparon_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionBrigadasParticiparon", item.iCveSIMS_EjecucionBrigadasParticiparon, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionBrigadasParticiparon_Leer_Response_DTO>("SIMS_EjecucionBrigadasParticiparon_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_sp_GetPorcentajeCumplimientoByDelegacion_Response_DTO>> SIMS_sp_GetPorcentajeCumplimientoByDelegacion(SIMS_sp_GetPorcentajeCumplimientoByDelegacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_sp_GetPorcentajeCumplimientoByDelegacion_Response_DTO>("SIMS_sp_GetPorcentajeCumplimientoByDelegacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_AlarmasGuard_Eliminar(SIMS_AlarmasGuard_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_AlarmasGuard_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_DatosSimulacroGabinete_Eliminar(SIMS_DatosSimulacroGabinete_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatosSimulacroGabinete", item.iCveSIMS_DatosSimulacroGabinete, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_DatosSimulacroGabinete_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EvaluacionGeneral_Eliminar(SIMS_EvaluacionGeneral_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EvaluacionGeneral", item.iCveSIMS_EvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EvaluacionGeneral_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_DatosSimulacroGabinete_Actualizar(SIMS_DatosSimulacroGabinete_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatosSimulacroGabinete", item.iCveSIMS_DatosSimulacroGabinete, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_DatosSimulacroGabinete_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar(SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoInstalado_Senalizado", item.iCveSIMS_EjecucionEquipoInstalado_Senalizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatEquipoUtlizado", item.iCveSIMS_CatEquipoUtlizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bInstalados", item.bInstalados, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bSenalizados", item.bSenalizados, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_sp_GetEstadisticasSimulacros_Response_DTO>> SIMS_sp_GetEstadisticasSimulacros()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<SIMS_sp_GetEstadisticasSimulacros_Response_DTO>("SIMS_sp_GetEstadisticasSimulacros", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_ListaEventosAnual_Leer_Response_DTO>> SIMS_ListaEventosAnual_Leer(SIMS_ListaEventosAnual_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosAnual_Leer_Response_DTO>("SIMS_ListaEventosAnual_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionPersonalEvacuado_Eliminar(SIMS_EjecucionPersonalEvacuado_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionPersonalEvacuado", item.iCveSIMS_EjecucionPersonalEvacuado, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionPersonalEvacuado_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EvaluacionGeneral_Actualizar(SIMS_EvaluacionGeneral_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EvaluacionGeneral", item.iCveSIMS_EvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatCalificacionEvaluacionGeneral", item.iCveSIMS_CatCalificacionEvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatEvaluacionGeneral", item.iCveSIMS_CatEvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EvaluacionGeneral_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_EjecucionParticipantesAutoridades_Leer_Response_DTO>> SIMS_EjecucionParticipantesAutoridades_Leer(SIMS_EjecucionParticipantesAutoridades_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionParticipantesAutoridades", item.iCveSIMS_EjecucionParticipantesAutoridades, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionParticipantesAutoridades_Leer_Response_DTO>("SIMS_EjecucionParticipantesAutoridades_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionEquipoUsado_Crear_Response_DTO>> SIMS_EjecucionEquipoUsado_Crear(SIMS_EjecucionEquipoUsado_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoUsado", item.iCveSIMS_EjecucionEquipoUsado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatEquipoUtlizado", item.iCveSIMS_CatEquipoUtlizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionEquipoUsado_Crear_Response_DTO>("SIMS_EjecucionEquipoUsado_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_ListaEventosOOAD_Leer_Response_DTO>> SIMS_ListaEventosOOAD_Leer(SIMS_ListaEventosOOAD_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosOOAD_Leer_Response_DTO>("SIMS_ListaEventosOOAD_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<dynamic>> SIMS_EvaluacionGeneral_Leer(SIMS_EvaluacionGeneral_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EvaluacionGeneral", item.iCveSIMS_EvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync("SIMS_EvaluacionGeneral_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EvaluacionGeneral_Crear_Response_DTO>> SIMS_EvaluacionGeneral_Crear(SIMS_EvaluacionGeneral_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EvaluacionGeneral", item.iCveSIMS_EvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatCalificacionEvaluacionGeneral", item.iCveSIMS_CatCalificacionEvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatEvaluacionGeneral", item.iCveSIMS_CatEvaluacionGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EvaluacionGeneral_Crear_Response_DTO>("SIMS_EvaluacionGeneral_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<dynamic>> SIMS_EvaluacionGeneralDetalle_Leer(SIMS_EvaluacionGeneralDetalle_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync("SIMS_EvaluacionGeneralDetalle_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionPersonalEvacuado_Crear_Response_DTO>> SIMS_EjecucionPersonalEvacuado_Crear(SIMS_EjecucionPersonalEvacuado_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionPersonalEvacuado", item.iCveSIMS_EjecucionPersonalEvacuado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatPersonalEvacuado", item.iCveSIMS_CatPersonalEvacuado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iValor", item.iValor, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionPersonalEvacuado_Crear_Response_DTO>("SIMS_EjecucionPersonalEvacuado_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionEquipoUsado_Actualizar(SIMS_EjecucionEquipoUsado_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoUsado", item.iCveSIMS_EjecucionEquipoUsado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatEquipoUtlizado", item.iCveSIMS_CatEquipoUtlizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionEquipoUsado_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<dynamic>> SIMS_Ejecucion_Leer(SIMS_Ejecucion_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_Ejecucion", item.iCveSIMS_Ejecucion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync("SIMS_Ejecucion_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionParticipantesAutoridades_Eliminar(SIMS_EjecucionParticipantesAutoridades_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionParticipantesAutoridades", item.iCveSIMS_EjecucionParticipantesAutoridades, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionParticipantesAutoridades_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_General_Crear_Response_DTO>> SIMS_General_Crear(SIMS_General_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPoblacionFija", item.iPoblacionFija, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPoblacionFlotante", item.iPoblacionFlotante, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNiveles", item.iNiveles, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtrosParticipantesAutoridades", item.cOtrosParticipantesAutoridades, DbType.String, ParameterDirection.Input);
            parameters.Add("@bElevadores", item.bElevadores, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bEscalerasdeEmergencia", item.bEscalerasdeEmergencia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bEstacionamiento", item.bEstacionamiento, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bHelipuerto", item.bHelipuerto, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bSalidasdeEmergencia", item.bSalidasdeEmergencia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bRampasdeEmergencia", item.bRampasdeEmergencia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@bSimulacro5Junio", item.bSimulacro5Junio, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bSimulacroAnual1985", item.bSimulacroAnual1985, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_General_Crear_Response_DTO>("SIMS_General_Crear", parameters, commandType: CommandType.StoredProcedure);

            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionBrigadasParticiparon_Crear_Response_DTO>> SIMS_EjecucionBrigadasParticiparon_Crear(SIMS_EjecucionBrigadasParticiparon_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionBrigadasParticiparon", item.iCveSIMS_EjecucionBrigadasParticiparon, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatBrigadas", item.iCveSIMS_CatBrigadas, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionBrigadasParticiparon_Crear_Response_DTO>("SIMS_EjecucionBrigadasParticiparon_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionEquipoInstalado_Senalizado_Crear_Response_DTO>> SIMS_EjecucionEquipoInstalado_Senalizado_Crear(SIMS_EjecucionEquipoInstalado_Senalizado_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoInstalado_Senalizado", item.iCveSIMS_EjecucionEquipoInstalado_Senalizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatEquipoUtlizado", item.iCveSIMS_CatEquipoUtlizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bInstalados", item.bInstalados, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bSenalizados", item.bSenalizados, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionEquipoInstalado_Senalizado_Crear_Response_DTO>("SIMS_EjecucionEquipoInstalado_Senalizado_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionSIAlertamiento_Actualizar(SIMS_EjecucionSIAlertamiento_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionSIAlertamiento", item.iCveSIMS_EjecucionSIAlertamiento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatSIAlertamiento", item.iCveSIMS_CatSIAlertamiento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionSIAlertamiento_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_AlarmasGuard_Verificacion(SIMS_AlarmasGuard_Verificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iMes", item.iMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_AlarmasGuard_Verificacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_Modelo_Response_DTO>> SIMS_Modelo(SIMS_Modelo_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_Modelo_Response_DTO>("SIMS_Modelo", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_AlarmasOOAD_Crear_Response_DTO>> SIMS_AlarmasOOAD_Crear(SIMS_AlarmasOOAD_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iAlarmaProgramacionesMes", item.iAlarmaProgramacionesMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaIncompletosPeriodo", item.iAlarmaIncompletosPeriodo, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_AlarmasOOAD_Crear_Response_DTO>("SIMS_AlarmasOOAD_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_ListaEventosGuarderia_Leer_Response_DTO>> SIMS_ListaEventosGuarderia_Leer(SIMS_ListaEventosGuarderia_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosGuarderia_Leer_Response_DTO>("SIMS_ListaEventosGuarderia_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_Ejecucion_Crear_Response_DTO>> SIMS_Ejecucion_Crear(SIMS_Ejecucion_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_Ejecucion", item.iCveSIMS_Ejecucion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatHipotesisPlanteada", item.iCveSIMS_CatHipotesisPlanteada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatTipoEvacuacion", item.iCveSIMS_CatTipoEvacuacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatTipoParticipacion", item.iCveSIMS_CatTipoParticipacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtraHipotesisPlanteada", item.cOtraHipotesisPlanteada, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtraInstitucionApoyo", item.cOtraInstitucionApoyo, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDuracionTotal", item.cDuracionTotal, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraInicio", item.cHoraInicio, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraTermino", item.cHoraTermino, DbType.String, ParameterDirection.Input);
            parameters.Add("@cTiempoEvacuacion", item.cTiempoEvacuacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@bEquipoIdentificacion", item.bEquipoIdentificacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPrevioAviso", item.bPrevioAviso, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReunionEvacuacion", item.bReunionEvacuacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bHoraSuenio", item.bHoraSuenio, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPresenciaPC", item.bPresenciaPC, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cBrigadaEspecial", item.cBrigadaEspecial, DbType.String, ParameterDirection.Input);
            parameters.Add("@cObservacionGeneral", item.cObservacionGeneral, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtroEquipoUtilizado", item.cOtroEquipoUtilizado, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtroSIAlertamiento", item.cOtroSIAlertamiento, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_Ejecucion_Crear_Response_DTO>("SIMS_Ejecucion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_AlarmasOOAD_Eliminar(SIMS_AlarmasOOAD_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_AlarmasOOAD_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionParticipantesAutoridades_Actualizar(SIMS_EjecucionParticipantesAutoridades_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionParticipantesAutoridades", item.iCveSIMS_EjecucionParticipantesAutoridades, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatParticipantesAutoridades", item.iCveSIMS_CatParticipantesAutoridades, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionParticipantesAutoridades_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_sp_GetConteoSimulacrosByUnidad_Response_DTO>> SIMS_sp_GetConteoSimulacrosByUnidad(SIMS_sp_GetConteoSimulacrosByUnidad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_sp_GetConteoSimulacrosByUnidad_Response_DTO>("SIMS_sp_GetConteoSimulacrosByUnidad", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionInstitucionApoyo_Crear_Response_DTO>> SIMS_EjecucionInstitucionApoyo_Crear(SIMS_EjecucionInstitucionApoyo_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionInstitucionApoyo", item.iCveSIMS_EjecucionInstitucionApoyo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatInstitucionApoyo", item.iCveSIMS_CatInstitucionApoyo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionInstitucionApoyo_Crear_Response_DTO>("SIMS_EjecucionInstitucionApoyo_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> Existe_SIMS_GuarderiaFecha(SIMS_ListaEventosGuarderia_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync("Existe_SIMS_GuarderiaFecha", parameters, commandType: CommandType.StoredProcedure);
            return result.Any();
        }

        public async Task<bool> SIMS_Ejecucion_Eliminar(SIMS_Ejecucion_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_Ejecucion", item.iCveSIMS_Ejecucion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_Ejecucion_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_DatosSimulacro_Actualizar(SIMS_DatosSimulacro_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatoSimilacro", item.iCveSIMS_DatoSimilacro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iEjecucion", item.iEjecucion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaReprogramacion", item.dFechaReprogramacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatMotivoSinSimulacro", item.iCveSIMS_CatMotivoSinSimulacro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtroMotivoSinSimulacro", item.cOtroMotivoSinSimulacro, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_DatosSimulacro_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_sp_GetSimulacrosByUnidad_Response_DTO>> SIMS_sp_GetSimulacrosByUnidad(SIMS_sp_GetSimulacrosByUnidad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_sp_GetSimulacrosByUnidad_Response_DTO>("SIMS_sp_GetSimulacrosByUnidad", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_AlarmasOOAD_Actualizar(SIMS_AlarmasOOAD_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iAlarmaProgramacionesMes", item.iAlarmaProgramacionesMes, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAlarmaIncompletosPeriodo", item.iAlarmaIncompletosPeriodo, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_AlarmasOOAD_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_EjecucionPersonalEvacuado_Leer_Response_DTO>> SIMS_EjecucionPersonalEvacuado_Leer(SIMS_EjecucionPersonalEvacuado_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionPersonalEvacuado", item.iCveSIMS_EjecucionPersonalEvacuado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionPersonalEvacuado_Leer_Response_DTO>("SIMS_EjecucionPersonalEvacuado_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_EjecucionSIAlertamiento_Eliminar(SIMS_EjecucionSIAlertamiento_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionSIAlertamiento", item.iCveSIMS_EjecucionSIAlertamiento, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionSIAlertamiento_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_AlarmasGuard_Leer_Response_DTO>> SIMS_AlarmasGuard_Leer(SIMS_AlarmasGuard_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_AlarmasGuard_Leer_Response_DTO>("SIMS_AlarmasGuard_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionEquipoUsado_Leer_Response_DTO>> SIMS_EjecucionEquipoUsado_Leer(SIMS_EjecucionEquipoUsado_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoUsado", item.iCveSIMS_EjecucionEquipoUsado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionEquipoUsado_Leer_Response_DTO>("SIMS_EjecucionEquipoUsado_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_General_Actualizar(SIMS_General_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPoblacionFija", item.iPoblacionFija, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPoblacionFlotante", item.iPoblacionFlotante, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iNiveles", item.iNiveles, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtrosParticipantesAutoridades", item.cOtrosParticipantesAutoridades, DbType.String, ParameterDirection.Input);
            parameters.Add("@bElevadores", item.bElevadores, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bEscalerasdeEmergencia", item.bEscalerasdeEmergencia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bEstacionamiento", item.bEstacionamiento, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bHelipuerto", item.bHelipuerto, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bSalidasdeEmergencia", item.bSalidasdeEmergencia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bRampasdeEmergencia", item.bRampasdeEmergencia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@bSimulacro5Junio", item.bSimulacro5Junio, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bSimulacroAnual1985", item.bSimulacroAnual1985, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_General_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_ListaEventosGeneralGuarderia_Leer_Response_DTO>> SIMS_ListaEventosGeneralGuarderia_Leer(SIMS_ListaEventosGeneralGuarderia_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaSimulacro", item.dFechaSimulacro, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosGeneralGuarderia_Leer_Response_DTO>("SIMS_ListaEventosGeneralGuarderia_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_Registro_Ejecucion(SIMS_Registro_Ejecucion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatHipotesisPlanteada", item.iCveSIMS_CatHipotesisPlanteada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatTipoEvacuacion", item.iCveSIMS_CatTipoEvacuacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatTipoParticipacion", item.iCveSIMS_CatTipoParticipacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtraHipotesisPlanteada", item.cOtraHipotesisPlanteada, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtraInstitucionApoyo", item.cOtraInstitucionApoyo, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDuracionTotal", item.cDuracionTotal, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraInicio", item.cHoraInicio, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraTermino", item.cHoraTermino, DbType.String, ParameterDirection.Input);
            parameters.Add("@cTiempoEvacuacion", item.cTiempoEvacuacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@bEquipoIdentificacion", item.bEquipoIdentificacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPrevioAviso", item.bPrevioAviso, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReunionEvacuacion", item.bReunionEvacuacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bHoraSuenio", item.bHoraSuenio, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPresenciaPC", item.bPresenciaPC, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cBrigadaEspecial", item.cBrigadaEspecial, DbType.String, ParameterDirection.Input);
            parameters.Add("@cObservacionGeneral", item.cObservacionGeneral, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtroEquipoUtilizado", item.cOtroEquipoUtilizado, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtroSIAlertamiento", item.cOtroSIAlertamiento, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_Registro_Ejecucion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_EjecucionSIAlertamiento_Crear_Response_DTO>> SIMS_EjecucionSIAlertamiento_Crear(SIMS_EjecucionSIAlertamiento_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionSIAlertamiento", item.iCveSIMS_EjecucionSIAlertamiento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatSIAlertamiento", item.iCveSIMS_CatSIAlertamiento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionSIAlertamiento_Crear_Response_DTO>("SIMS_EjecucionSIAlertamiento_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO>> SIMS_ListaEventosOOADCumplimiento_Leer(SIMS_ListaEventosOOADCumplimiento_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO>("SIMS_ListaEventosOOADCumplimiento_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO>> SIMS_ListaEventosGuardCumplimiento_Leer(SIMS_ListaEventosGuardCumplimiento_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO>("SIMS_ListaEventosGuardCumplimiento_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_General_Eliminar(SIMS_General_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_General_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_AlarmasOOAD_Leer_Response_DTO>> SIMS_AlarmasOOAD_Leer(SIMS_AlarmasOOAD_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveAlarma", item.iCveAlarma, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_AlarmasOOAD_Leer_Response_DTO>("SIMS_AlarmasOOAD_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_DatosSimulacro_Crear_Response_DTO>> SIMS_DatosSimulacro_Crear(SIMS_DatosSimulacro_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_DatoSimilacro", item.iCveSIMS_DatoSimilacro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iEjecucion", item.iEjecucion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaReprogramacion", item.dFechaReprogramacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatMotivoSinSimulacro", item.iCveSIMS_CatMotivoSinSimulacro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtroMotivoSinSimulacro", item.cOtroMotivoSinSimulacro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_DatosSimulacro_Crear_Response_DTO>("SIMS_DatosSimulacro_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionEquipoInstalado_Senalizado_Leer_Response_DTO>> SIMS_EjecucionEquipoInstalado_Senalizado_Leer(SIMS_EjecucionEquipoInstalado_Senalizado_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionEquipoInstalado_Senalizado", item.iCveSIMS_EjecucionEquipoInstalado_Senalizado, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionEquipoInstalado_Senalizado_Leer_Response_DTO>("SIMS_EjecucionEquipoInstalado_Senalizado_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<SIMS_EjecucionSIAlertamiento_Leer_Response_DTO>> SIMS_EjecucionSIAlertamiento_Leer(SIMS_EjecucionSIAlertamiento_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionSIAlertamiento", item.iCveSIMS_EjecucionSIAlertamiento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_EjecucionSIAlertamiento_Leer_Response_DTO>("SIMS_EjecucionSIAlertamiento_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> SIMS_Ejecucion_Actualizar(SIMS_Ejecucion_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_Ejecucion", item.iCveSIMS_Ejecucion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatHipotesisPlanteada", item.iCveSIMS_CatHipotesisPlanteada, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatTipoEvacuacion", item.iCveSIMS_CatTipoEvacuacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatTipoParticipacion", item.iCveSIMS_CatTipoParticipacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cOtraHipotesisPlanteada", item.cOtraHipotesisPlanteada, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtraInstitucionApoyo", item.cOtraInstitucionApoyo, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDuracionTotal", item.cDuracionTotal, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraInicio", item.cHoraInicio, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraTermino", item.cHoraTermino, DbType.String, ParameterDirection.Input);
            parameters.Add("@cTiempoEvacuacion", item.cTiempoEvacuacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@bEquipoIdentificacion", item.bEquipoIdentificacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPrevioAviso", item.bPrevioAviso, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReunionEvacuacion", item.bReunionEvacuacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bHoraSuenio", item.bHoraSuenio, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bPresenciaPC", item.bPresenciaPC, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cBrigadaEspecial", item.cBrigadaEspecial, DbType.String, ParameterDirection.Input);
            parameters.Add("@cObservacionGeneral", item.cObservacionGeneral, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtroEquipoUtilizado", item.cOtroEquipoUtilizado, DbType.String, ParameterDirection.Input);
            parameters.Add("@cOtroSIAlertamiento", item.cOtroSIAlertamiento, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_Ejecucion_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> SIMS_EjecucionBrigadasParticiparon_Actualizar(SIMS_EjecucionBrigadasParticiparon_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_EjecucionBrigadasParticiparon", item.iCveSIMS_EjecucionBrigadasParticiparon, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSIMS_CatBrigadas", item.iCveSIMS_CatBrigadas, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bValor", item.bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("SIMS_EjecucionBrigadasParticiparon_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<SIMS_Eliminar_Registro_Response_DTO>> SIMS_Eliminar_Registro(SIMS_Eliminar_Registro_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveSIMS_General", item.iCveSIMS_General, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<SIMS_Eliminar_Registro_Response_DTO>("SIMS_Eliminar_Registro", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

    }
}
