using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class BRRepository : IBRRepository
    {
        private readonly IDbConnection _dbConnection;

        public BRRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<BR_Observacion_ConsultarPorBrote_Response_DTO>> BR_Observacion_ConsultarPorBrote(BR_Observacion_ConsultarPorBrote_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveBroteGuarderia", item.p_iCveBroteGuarderia, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Observacion_ConsultarPorBrote_Response_DTO>("BR_Observacion_ConsultarPorBrote", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Censo_ConsultarGeneral_Response_DTO>> BR_Censo_ConsultarGeneral(BR_Censo_ConsultarGeneral_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iEstatus", item.p_iEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCURP", item.p_cCURP, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ConsultarGeneral_Response_DTO>("BR_Censo_ConsultarGeneral", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Registro_ActualizarEstatus(BR_Registro_ActualizarEstatus_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatus", item.p_iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioBrote", item.p_dFechaInicioBrote, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaUltimoCaso", item.p_dFechaUltimoCaso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaCierreBrote", item.p_dFechaCierreBrote, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bCasoAislado", item.p_bCasoAislado, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bAislamientoSalas", item.p_bAislamientoSalas, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bCierreTempSalas", item.p_bCierreTempSalas, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaNotificacionUMF", item.p_dFechaNotificacionUMF, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaNotificacionDG", item.p_dFechaNotificacionDG, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_cObservacionesAdicionales", item.p_cObservacionesAdicionales, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCvePatologia", item.p_iCvePatologia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtraPatologia", item.p_cOtraPatologia, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveFuenteContagio", item.p_iCveFuenteContagio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtraFuenteContagio", item.p_cOtraFuenteContagio, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveMedioNotificacionRVE", item.p_iCveMedioNotificacionRVE, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtroMedioNotificacionRVE", item.p_cOtroMedioNotificacionRVE, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveMedioNotificacionDG", item.p_iCveMedioNotificacionDG, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtroMedioNotificacionDG", item.p_cOtroMedioNotificacionDG, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bForzarNulos", item.p_bForzarNulos, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bVisitaRVE", item.p_bVisitaRVE, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaVisitaRVE", item.p_dFechaVisitaRVE, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioSintomasPrimerCaso", item.p_dFechaInicioSintomasPrimerCaso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bCierreGuarderia", item.p_bCierreGuarderia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dCierreGuarderiaInicio", item.p_dCierreGuarderiaInicio, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dCierreGuarderiaTermino", item.p_dCierreGuarderiaTermino, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Registro_ActualizarEstatus", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Medida_ActualizarSala(BR_Medida_ActualizarSala_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveSala", item.p_iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_dAislamientoInicio", item.p_dAislamientoInicio, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dAislamientoTermino", item.p_dAislamientoTermino, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dCierreInicio", item.p_dCierreInicio, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dCierreTermino", item.p_dCierreTermino, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bExaustivo", item.p_bExaustivo, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bAislamiento", item.p_bAislamiento, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bCierreTemporal", item.p_bCierreTemporal, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Medida_ActualizarSala", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Medida_ConsultarPorSala_Response_DTO>> BR_Medida_ConsultarPorSala(BR_Medida_ConsultarPorSala_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Medida_ConsultarPorSala_Response_DTO>("BR_Medida_ConsultarPorSala", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Registro_ContarPrioridad(BR_Registro_ContarPrioridad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Registro_ContarPrioridad", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Registro_ConsultarPorId_Response_DTO>> BR_Registro_ConsultarPorId(BR_Registro_ConsultarPorId_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveGeneral", item.p_iCveGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Registro_ConsultarPorId_Response_DTO>("BR_Registro_ConsultarPorId", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Medida_ActualizarGeneral(BR_Medida_ActualizarGeneral_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveMedida", item.p_iCveMedida, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_bValor", item.p_bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Medida_ActualizarGeneral", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Observacion_ConsultarActivas_Response_DTO>> BR_Observacion_ConsultarActivas(BR_Observacion_ConsultarActivas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveObservador", item.p_iCveObservador, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Observacion_ConsultarActivas_Response_DTO>("BR_Observacion_ConsultarActivas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_CorregisEstatusObservaciones(BR_CorregisEstatusObservaciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveCatEstatus", item.p_iCveCatEstatus, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_CorregisEstatusObservaciones", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Registro_ReporteRespuestas()
        {
            var parameters = new DynamicParameters();
            await _dbConnection.ExecuteAsync("BR_Registro_ReporteRespuestas", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Observacion_Consultar_Response_DTO>> BR_Observacion_Consultar(BR_Observacion_Consultar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveCampo", item.p_iCveCampo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveRol", item.p_iCveRol, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Observacion_Consultar_Response_DTO>("BR_Observacion_Consultar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Registro_ReporteGuarderia(BR_Registro_ReporteGuarderia_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Registro_ReporteGuarderia", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Observacion_Insertar_Response_DTO>> BR_Observacion_Insertar(BR_Observacion_Insertar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveCampo", item.p_iCveCampo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cObservacion", item.p_cObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoObservador", item.p_iCveTipoObservador, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_dFechaObservacion", item.p_dFechaObservacion, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Observacion_Insertar_Response_DTO>("BR_Observacion_Insertar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Medida_ConsultarGenerales_Response_DTO>> BR_Medida_ConsultarGenerales(BR_Medida_ConsultarGenerales_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Medida_ConsultarGenerales_Response_DTO>("BR_Medida_ConsultarGenerales", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Censo_ValidarMedidas_Response_DTO>> BR_Censo_ValidarMedidas(BR_Censo_ValidarMedidas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ValidarMedidas_Response_DTO>("BR_Censo_ValidarMedidas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_ReadEventosPrioridadMensajes(BR_ReadEventosPrioridadMensajes_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCFolio", item.p_iCFolio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_ReadEventosPrioridadMensajes", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Censo_ConsultarConfirmados_Response_DTO>> BR_Censo_ConsultarConfirmados(BR_Censo_ConsultarConfirmados_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iEstatus", item.p_iEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCURP", item.p_cCURP, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ConsultarConfirmados_Response_DTO>("BR_Censo_ConsultarConfirmados", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Instruccion_Consultar_Response_DTO>> BR_Instruccion_Consultar(BR_Instruccion_Consultar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveMedidasAccion", item.p_iCveMedidasAccion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Instruccion_Consultar_Response_DTO>("BR_Instruccion_Consultar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_RepoteRegistros()
        {
            var parameters = new DynamicParameters();
            await _dbConnection.ExecuteAsync("BR_RepoteRegistros", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Factor_Consultar_Response_DTO>> BR_Factor_Consultar(BR_Factor_Consultar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Factor_Consultar_Response_DTO>("BR_Factor_Consultar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_RepoteRegistrosGuard(BR_RepoteRegistrosGuard_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_RepoteRegistrosGuard", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Observacion_Desactivar_Response_DTO>> BR_Observacion_Desactivar(BR_Observacion_Desactivar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveObservacion", item.p_iCveObservacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Observacion_Desactivar_Response_DTO>("BR_Observacion_Desactivar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Censo_Reporte_Response_DTO>> BR_Censo_Reporte()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<BR_Censo_Reporte_Response_DTO>("BR_Censo_Reporte", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Registro_ConsultarPrioridad(BR_Registro_ConsultarPrioridad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Registro_ConsultarPrioridad", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Censo_ConsultarListaPersonas_Response_DTO>> BR_Censo_ConsultarListaPersonas(BR_Censo_ConsultarListaPersonas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveBroteGuarderia", item.p_iCveBroteGuarderia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoPersona", item.p_iCveTipoPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ConsultarListaPersonas_Response_DTO>("BR_Censo_ConsultarListaPersonas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_ReadNotificacionDetalle_Response_DTO>> BR_ReadNotificacionDetalle(BR_ReadNotificacionDetalle_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveBroteGuard", item.p_iCveBroteGuard, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_ReadNotificacionDetalle_Response_DTO>("BR_ReadNotificacionDetalle", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Registro_ConsultarPrioridadDetalle(BR_Registro_ConsultarPrioridadDetalle_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCFolio", item.p_iCFolio, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Registro_ConsultarPrioridadDetalle", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_RepoteCenso_Response_DTO>> BR_RepoteCenso()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<BR_RepoteCenso_Response_DTO>("BR_RepoteCenso", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_CensoGuarderia_Reporte(BR_CensoGuarderia_Reporte_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_CensoGuarderia_Reporte", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Censo_ConsultarRangoFechas_Response_DTO>> BR_Censo_ConsultarRangoFechas(BR_Censo_ConsultarRangoFechas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ConsultarRangoFechas_Response_DTO>("BR_Censo_ConsultarRangoFechas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_ReadEventosPrioridad(BR_ReadEventosPrioridad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_ReadEventosPrioridad", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Censo_EliminarPersona(BR_Censo_EliminarPersona_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveCenso", item.p_iCveCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveRegistroPersona", item.p_iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Censo_EliminarPersona", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Registro_ConsultarLista_Response_DTO>> BR_Registro_ConsultarLista(BR_Registro_ConsultarLista_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cNombreGuarderia", item.p_cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCvePatologia", item.p_iCvePatologia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaInicioBrote", item.dFechaInicioBrote, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaActualizacion", item.dFechaActualizacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_iCveCatEstatus", item.p_iCveCatEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@b_Todos", item.b_Todos, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Registro_ConsultarLista_Response_DTO>("BR_Registro_ConsultarLista", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Censo_RecalcularContadores_Response_DTO>> BR_Censo_RecalcularContadores(BR_Censo_RecalcularContadores_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_RecalcularContadores_Response_DTO>("BR_Censo_RecalcularContadores", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Censo_ActualizarContador(BR_Censo_ActualizarContador_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoPersona", item.p_iCveTipoPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveSala", item.p_iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoMovimiento", item.p_iCveTipoMovimiento, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Censo_ActualizarContador", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Censo_InicializarBrote(BR_Censo_InicializarBrote_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Censo_InicializarBrote", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Medida_ConsultarEspecificas_Response_DTO>> BR_Medida_ConsultarEspecificas(BR_Medida_ConsultarEspecificas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Medida_ConsultarEspecificas_Response_DTO>("BR_Medida_ConsultarEspecificas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Medida_ActualizarEspecifica(BR_Medida_ActualizarEspecifica_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveMedida", item.p_iCveMedida, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_bValor", item.p_bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Medida_ActualizarEspecifica", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Registro_ReporteGeneral()
        {
            var parameters = new DynamicParameters();
            await _dbConnection.ExecuteAsync("BR_Registro_ReporteGeneral", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Observacion_Crear(BR_Observacion_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveCampo", item.p_iCveCampo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoObservador", item.p_iCveTipoObservador, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cObservacion", item.p_cObservacion, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Observacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Registro_ConsultarDetalle_Response_DTO>> BR_Registro_ConsultarDetalle(BR_Registro_ConsultarDetalle_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveBroteGuard", item.p_iCveBroteGuard, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Registro_ConsultarDetalle_Response_DTO>("BR_Registro_ConsultarDetalle", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Censo_Insertar(BR_Censo_Insertar_DTO item)
        {
            await ValidarEstatusCenso(item.p_iCveEstatusCenso);
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveRegistroPersona", item.p_iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCURP", item.p_cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoPersona", item.p_iCveTipoPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveSala", item.p_iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoManejo", item.p_iCveTipoManejo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoMuestra", item.p_iCveTipoMuestra, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAniosAlCenso", item.p_iAniosAlCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iMesesAlCenso", item.p_iMesesAlCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cNSS", item.p_cNSS, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cDescPuesto", item.p_cDescPuesto, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cOtraTipoMuestra", item.p_cOtraTipoMuestra, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cResultadoLaboratorio", item.p_cResultadoLaboratorio, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cDiagnosticoFinal", item.p_cDiagnosticoFinal, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cObservaciones", item.p_cObservaciones, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioSintomas", item.p_dFechaInicioSintomas, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaAtencionMedica", item.p_dFechaAtencionMedica, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bTomoMuestra", item.p_bTomoMuestra, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaMuestra", item.p_dFechaMuestra, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bReingresoGuarderia", item.p_bReingresoGuarderia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaReingresoGuarderia", item.p_dFechaReingresoGuarderia, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bDefuncion", item.p_bDefuncion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaDefuncion", item.p_dFechaDefuncion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatusCenso", item.p_iCveEstatusCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCvePatologia", item.p_iCvePatologia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_bHospSecSalIMSS", item.p_bHospSecSalIMSS, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cHospSecSalIMSS", item.p_cHospSecSalIMSS, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bHospSecSalPriv", item.p_bHospSecSalPriv, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cHospSecSalPriv", item.p_cHospSecSalPriv, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bHospSecSalOtro", item.p_bHospSecSalOtro, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cHospSecSalOtro", item.p_cHospSecSalOtro, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dHospFechaIngreso", item.p_dHospFechaIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dHospFechaEgreso", item.p_dHospFechaEgreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_iCveDiagnosticoUnificado", item.p_iCveDiagnosticoUnificado, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Censo_Insertar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        private async Task ValidarEstatusCenso(int? estatus)
        {
            if (!estatus.HasValue || estatus.Value <= 0)
                throw new ArgumentException("El Estatus Diagnóstico es obligatorio.");
            var existe = await _dbConnection.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM dbo.BR_CatCensoEstatus WHERE iCveEstatusCenso = @estatus", new { estatus });
            if (existe == 0)
                throw new ArgumentException("El Estatus Diagnóstico seleccionado no existe en el catálogo.");
        }

        public async Task<bool> BR_Censo_Actualizar(BR_Censo_Insertar_DTO item)
        {
            await ValidarEstatusCenso(item.p_iCveEstatusCenso);
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveCenso", item.p_iCveCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveRegistroPersona", item.p_iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCURP", item.p_cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoPersona", item.p_iCveTipoPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveSala", item.p_iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoManejo", item.p_iCveTipoManejo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveTipoMuestra", item.p_iCveTipoMuestra, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iAniosAlCenso", item.p_iAniosAlCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iMesesAlCenso", item.p_iMesesAlCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cNSS", item.p_cNSS, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cDescPuesto", item.p_cDescPuesto, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cOtraTipoMuestra", item.p_cOtraTipoMuestra, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cResultadoLaboratorio", item.p_cResultadoLaboratorio, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cDiagnosticoFinal", item.p_cDiagnosticoFinal, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cObservaciones", item.p_cObservaciones, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioSintomas", item.p_dFechaInicioSintomas, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaAtencionMedica", item.p_dFechaAtencionMedica, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bTomoMuestra", item.p_bTomoMuestra, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaMuestra", item.p_dFechaMuestra, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bReingresoGuarderia", item.p_bReingresoGuarderia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaReingresoGuarderia", item.p_dFechaReingresoGuarderia, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_bDefuncion", item.p_bDefuncion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_dFechaDefuncion", item.p_dFechaDefuncion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatusCenso", item.p_iCveEstatusCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCvePatologia", item.p_iCvePatologia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_bHospSecSalIMSS", item.p_bHospSecSalIMSS, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cHospSecSalIMSS", item.p_cHospSecSalIMSS, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bHospSecSalPriv", item.p_bHospSecSalPriv, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cHospSecSalPriv", item.p_cHospSecSalPriv, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bHospSecSalOtro", item.p_bHospSecSalOtro, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_cHospSecSalOtro", item.p_cHospSecSalOtro, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dHospFechaIngreso", item.p_dHospFechaIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dHospFechaEgreso", item.p_dHospFechaEgreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_iCveDiagnosticoUnificado", item.p_iCveDiagnosticoUnificado, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Censo_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Censo_Consultar_Response_DTO>> BR_Censo_Consultar(BR_Censo_Consultar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCURP", item.p_cCURP, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_Consultar_Response_DTO>("BR_Censo_Consultar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Registro_ContarPorEstatus_Response_DTO>> BR_Registro_ContarPorEstatus(BR_Registro_ContarPorEstatus_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Registro_ContarPorEstatus_Response_DTO>("BR_Registro_ContarPorEstatus", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Censo_ConsultarDetalle_Response_DTO>> BR_Censo_ConsultarDetalle(BR_Censo_ConsultarDetalle_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveCenso", item.p_iCveCenso, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ConsultarDetalle_Response_DTO>("BR_Censo_ConsultarDetalle", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Medida_ConsultarTotalCasos_Response_DTO>> BR_Medida_ConsultarTotalCasos(BR_Medida_ConsultarTotalCasos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Medida_ConsultarTotalCasos_Response_DTO>("BR_Medida_ConsultarTotalCasos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<BR_Censo_ConsultarDescartados_Response_DTO>> BR_Censo_ConsultarDescartados(BR_Censo_ConsultarDescartados_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.p_cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveLocalidad", item.p_cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveEsquema", item.p_cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cCveNumeroUnidad", item.p_cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ConsultarDescartados_Response_DTO>("BR_Censo_ConsultarDescartados", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> BR_Factor_Actualizar(BR_Factor_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveBroteGeneral", item.p_iCveBroteGeneral, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveFactor", item.p_iCveFactor, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_bValor", item.p_bValor, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Factor_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Censo_CorregirCURP(BR_Censo_CorregirCURP_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCenso", item.iCveCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCURPNueva", item.cCURPNueva, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Censo_CorregirCURP", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_RepoteRegistros_Resp()
        {
            var parameters = new DynamicParameters();
            await _dbConnection.ExecuteAsync("BR_RepoteRegistros_Resp", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> BR_Registro_Insertar(BR_Registro_Insertar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveUnica", item.p_iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveBroteGuarderia", item.p_iCveBroteGuarderia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCvePatologia", item.p_iCvePatologia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtraPatologia", item.p_cOtraPatologia, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveFuenteContagio", item.p_iCveFuenteContagio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtraFuenteContagio", item.p_cOtraFuenteContagio, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveMedioNotificacionRVE", item.p_iCveMedioNotificacionRVE, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtroMedioNotificacionRVE", item.p_cOtroMedioNotificacionRVE, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_iCveMedioNotificacionDG", item.p_iCveMedioNotificacionDG, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cOtroMedioNotificacionDG", item.p_cOtroMedioNotificacionDG, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_dFechaNotificacionUMF", item.p_dFechaNotificacionUMF, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaNotificacionDG", item.p_dFechaNotificacionDG, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioSintomasPrimerCaso", item.p_dFechaInicioSintomasPrimerCaso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaInicioBrote", item.p_dFechaInicioBrote, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaUltimoCaso", item.p_dFechaUltimoCaso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaCierreBrote", item.p_dFechaCierreBrote, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dFechaVisitaRVE", item.p_dFechaVisitaRVE, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dCierreGuarderiaInicio", item.p_dCierreGuarderiaInicio, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_dCierreGuarderiaTermino", item.p_dCierreGuarderiaTermino, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@p_cObservacionesAdicionales", item.p_cObservacionesAdicionales, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_bVisitaRVE", item.p_bVisitaRVE, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bCierreGuarderia", item.p_bCierreGuarderia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bAislamientoSalas", item.p_bAislamientoSalas, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bCierreTempSalas", item.p_bCierreTempSalas, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bEnvioEvidencias", item.p_bEnvioEvidencias, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_bCasoAislado", item.p_bCasoAislado, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@p_iCveCatEstatus", item.p_iCveCatEstatus, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("BR_Registro_Insertar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<BR_Censo_ActualizarEstatus_Response_DTO>> BR_Censo_ActualizarEstatus(BR_Censo_ActualizarEstatus_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iCveCenso", item.p_iCveCenso, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatus", item.p_iCveEstatus, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<BR_Censo_ActualizarEstatus_Response_DTO>("BR_Censo_ActualizarEstatus", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

    }
}
