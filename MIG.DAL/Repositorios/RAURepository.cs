using Dapper;
using Microsoft.AspNetCore.Mvc;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class RAURepository : IRAURepository
    {
        private readonly IDbConnection _dbConnection;

        public RAURepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes(RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSitioAnatomico", item.iCveSitioAnatomico, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_Notificacion_Response_DTO>> RAU_RegistroEvento_Notificacion(RAU_RegistroEvento_Notificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveClasificacion", item.iCveClasificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveLugarEvento", item.iCveLugarEvento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveActividad", item.iCveActividad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cMotivo5Dias", item.cMotivo5Dias, DbType.String, ParameterDirection.Input);
            parameters.Add("@cRelatoCircuntanciado", item.cRelatoCircuntanciado, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraIdentificacion", item.cHoraIdentificacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cObservacionAdicional", item.cObservacionAdicional, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_Notificacion_Response_DTO>("RAU_RegistroEvento_Notificacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EditarEvento_Notificacion(RAU_EditarEvento_Notificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveLugarEvento", item.iCveLugarEvento, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveActividad", item.iCveActividad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cMotivo5Dias", item.cMotivo5Dias, DbType.String, ParameterDirection.Input);
            parameters.Add("@cRelatoCircuntanciado", item.cRelatoCircuntanciado, DbType.String, ParameterDirection.Input);
            parameters.Add("@cHoraIdentificacion", item.cHoraIdentificacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveClasificacion", item.iCveClasificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cObservacionAdicional", item.cObservacionAdicional, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EditarEvento_Notificacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_ActualizarEstatus_Notificacion(RAU_ActualizarEstatus_Notificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_Notificacion_ActualizarEstatus", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetEventosByUnidad_Response_DTO>> RAU_sp_GetEventosByUnidad(RAU_sp_GetEventosByUnidad_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetEventosByUnidad_Response_DTO>("RAU_sp_GetEventosByUnidad", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllSignosSintomas_Response_DTO>> RAU_sp_GetAllSignosSintomas(RAU_sp_GetAllSignosSintomas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllSignosSintomas_Response_DTO>("RAU_sp_GetAllSignosSintomas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteCierre_Response_DTO>> RAU_RegistroEvento_ReporteCierre(RAU_RegistroEvento_ReporteCierre_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iTotalValoracionesGeneradas", item.iTotalValoracionesGeneradas, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bBajaGuarderia", item.bBajaGuarderia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@dFechaBaja", item.dFechaBaja, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@bReincorporacionGuarderia", item.bReincorporacionGuarderia, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cMotivoNoReincorporacion", item.cMotivoNoReincorporacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaReincorporacionGuarderia", item.dFechaReincorporacionGuarderia, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaCierre", item.dFechaCierre, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@bConfirmacionMaltrato", item.bConfirmacionMaltrato, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveDiagnosticoUnificado", item.iCveDiagnosticoUnificado, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteCierre_Response_DTO>("RAU_RegistroEvento_ReporteCierre", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaComplicacion(RAU_EliminarEvento_ReporteAtnMedicaComplicacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAtnMedicaComplicacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaIndicaciones(RAU_EliminarEvento_ReporteAtnMedicaIndicaciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAtnMedicaIndicaciones", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllSitiosAnatomicos_Response_DTO>> RAU_sp_GetAllSitiosAnatomicos(RAU_sp_GetAllSitiosAnatomicos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllSitiosAnatomicos_Response_DTO>("RAU_sp_GetAllSitiosAnatomicos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllSecciones_Response_DTO>> RAU_sp_GetAllSecciones(RAU_sp_GetAllSecciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllSecciones_Response_DTO>("RAU_sp_GetAllSecciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllProfesionalesSaludIndico_Response_DTO>> RAU_sp_GetAllProfesionalesSaludIndico(RAU_sp_GetAllProfesionalesSaludIndico_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllProfesionalesSaludIndico_Response_DTO>("RAU_sp_GetAllProfesionalesSaludIndico", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSospMaltratoTipoLesion(RAU_EliminarEvento_ReporteSospMaltratoTipoLesion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteSospMaltratoTipoLesion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedicaProfSalud_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedicaProfSalud(RAU_RegistroEvento_ReporteAtnMedicaProfSalud_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveProfesionalSalud", item.iCveProfesionalSalud, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleEspecialistaOtro", item.cDetalleEspecialistaOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAtnMedicaProfSalud_Response_DTO>("RAU_RegistroEvento_ReporteAtnMedicaProfSalud", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccSitAnatLes_Response_DTO>> RAU_RegistroEvento_ReporteAccSitAnatLes(RAU_RegistroEvento_ReporteAccSitAnatLes_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSitioAnatomico", item.iCveSitioAnatomico, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAccSitAnatLes_Response_DTO>("RAU_RegistroEvento_ReporteAccSitAnatLes", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_Cierre(RAU_EliminarEvento_Cierre_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_Cierre", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_EliminarEvento_ReporteCierreComplicacion(RAU_EliminarEvento_ReporteCierreComplicacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteCierreComplicacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccConsecuencia(RAU_EliminarEvento_ReporteAccConsecuencia_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAccConsecuencia", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllTiposLesion_Response_DTO>> RAU_sp_GetAllTiposLesion(RAU_sp_GetAllTiposLesion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllTiposLesion_Response_DTO>("RAU_sp_GetAllTiposLesion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_RegistroEvento_Firma(RAU_RegistroEvento_Firma_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_RegistroEvento_Firma", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSignosSintomas(RAU_EliminarEvento_ReporteSignosSintomas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteSignosSintomas", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllTiposObservador_Response_DTO>> RAU_sp_GetAllTiposObservador(RAU_sp_GetAllTiposObservador_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllTiposObservador_Response_DTO>("RAU_sp_GetAllTiposObservador", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarDatosClasificacion(RAU_EliminarDatosClasificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarDatosClasificacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_EliminarEventosClasificacion(RAU_EliminarEventosClasificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveClasificacion", item.iCveClasificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEventosClasificacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_ReporteActualizado(RAU_ReporteActualizado_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_ReporteActualizado", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_VerificarAlarmas(RAU_VerificarAlarmas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_VerificarAlarmas", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedicaIndicaciones(RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveProfesionalSaludIndico", item.iCveProfesionalSaludIndico, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalle", item.cDetalle, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaHospitalIngreso", item.dFechaHospitalIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaHospitalEgreso", item.dFechaHospitalEgreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iSuspensionDias", item.iSuspensionDias, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaSuspensionInicio", item.dFechaSuspensionInicio, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_Response_DTO>("RAU_RegistroEvento_ReporteAtnMedicaIndicaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllAgentes_Response_DTO>> RAU_sp_GetAllAgentes(RAU_sp_GetAllAgentes_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllAgentes_Response_DTO>("RAU_sp_GetAllAgentes", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteSeguimientos_Response_DTO>> RAU_RegistroEvento_ReporteSeguimientos(RAU_RegistroEvento_ReporteSeguimientos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaSeguimiento", item.dFechaSeguimiento, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveProfesionalSalud", item.iCveProfesionalSalud, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleEspecialistaOtro", item.cDetalleEspecialistaOtro, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDiagnostico", item.cDiagnostico, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteSeguimientos_Response_DTO>("RAU_RegistroEvento_ReporteSeguimientos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaSecSalud(RAU_EliminarEvento_ReporteAtnMedicaSecSalud_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAtnMedicaSecSalud", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> RAU_EliminarEvento_Detalles(RAU_EliminarEvento_Detalles_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_Detalles", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccAgente_Response_DTO>> RAU_RegistroEvento_ReporteAccAgente(RAU_RegistroEvento_ReporteAccAgente_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveAgente", item.iCveAgente, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAccAgente_Response_DTO>("RAU_RegistroEvento_ReporteAccAgente", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccSitAnatLes(RAU_EliminarEvento_ReporteAccSitAnatLes_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAccSitAnatLes", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_ReporteSospMaltratoAgresor_Response_DTO>> RAU_RegistroEvento_ReporteSospMaltratoAgresor(RAU_RegistroEvento_ReporteSospMaltratoAgresor_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveAgresor", item.iCveAgresor, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteSospMaltratoAgresor_Response_DTO>("RAU_RegistroEvento_ReporteSospMaltratoAgresor", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllCampos_Response_DTO>> RAU_sp_GetAllCampos(RAU_sp_GetAllCampos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllCampos_Response_DTO>("RAU_sp_GetAllCampos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetEstadisticasEventos_Response_DTO>> RAU_sp_GetEstadisticasEventos()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<RAU_sp_GetEstadisticasEventos_Response_DTO>("RAU_sp_GetEstadisticasEventos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteCierreComplicacion_Response_DTO>> RAU_RegistroEvento_ReporteCierreComplicacion(RAU_RegistroEvento_ReporteCierreComplicacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveComplicacion", item.iCveComplicacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDictamenCausaFallecimiento", item.cDictamenCausaFallecimiento, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDictamenDenuncia", item.cDictamenDenuncia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cFolioMO", item.cFolioMO, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDenunciaDependencia", item.cDenunciaDependencia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDenunciaPersona", item.cDenunciaPersona, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaDefuncion", item.dFechaDefuncion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaDenuncia", item.dFechaDenuncia, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteCierreComplicacion_Response_DTO>("RAU_RegistroEvento_ReporteCierreComplicacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllLugaresEvento_Response_DTO>> RAU_sp_GetAllLugaresEvento(RAU_sp_GetAllLugaresEvento_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllLugaresEvento_Response_DTO>("RAU_sp_GetAllLugaresEvento", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccConsecuencia_Response_DTO>> RAU_RegistroEvento_ReporteAccConsecuencia(RAU_RegistroEvento_ReporteAccConsecuencia_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveConsecuencia", item.iCveConsecuencia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAccConsecuencia_Response_DTO>("RAU_RegistroEvento_ReporteAccConsecuencia", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteSignosSintomas_Response_DTO>> RAU_RegistroEvento_ReporteSignosSintomas(RAU_RegistroEvento_ReporteSignosSintomas_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSignosSintomas", item.iCveSignosSintomas, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteSignosSintomas_Response_DTO>("RAU_RegistroEvento_ReporteSignosSintomas", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllComplicaciones_Response_DTO>> RAU_sp_GetAllComplicaciones(RAU_sp_GetAllComplicaciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllComplicaciones_Response_DTO>("RAU_sp_GetAllComplicaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetEventosByDelegacion_Response_DTO>> RAU_sp_GetEventosByDelegacion(RAU_sp_GetEventosByDelegacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetEventosByDelegacion_Response_DTO>("RAU_sp_GetEventosByDelegacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_Observaciones_Response_DTO>> RAU_RegistroEvento_Observaciones(RAU_RegistroEvento_Observaciones_DTO item)
        {
            if (item.iCveObservacion.HasValue && item.iCveObservacion.Value > 0)
            {
                var updateSql = @"UPDATE RAU_Observaciones 
                                  SET cObservacion = @cObservacion, 
                                      iCveEstatusObservacion = @iCveEstatusObservacion, 
                                      dFechaultimaActualizacion = GETDATE() 
                                  WHERE iCveObservacion = @iCveObservacion";
                
                await _dbConnection.ExecuteAsync(updateSql, new { 
                    cObservacion = item.cObservacion, 
                    iCveEstatusObservacion = item.iCveEstatusObservacion, 
                    iCveObservacion = item.iCveObservacion.Value 
                });

                return new List<RAU_RegistroEvento_Observaciones_Response_DTO> 
                { 
                    new RAU_RegistroEvento_Observaciones_Response_DTO { iCveObservacion = item.iCveObservacion.Value } 
                };
            }

            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSeccion", item.iCveSeccion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCampo", item.iCveCampo, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoObservador", item.iCveTipoObservador, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cObservacion", item.cObservacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaObservacion", item.dFechaObservacion, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_Observaciones_Response_DTO>("RAU_RegistroEvento_Observaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllSectoresSalud_Response_DTO>> RAU_sp_GetAllSectoresSalud(RAU_sp_GetAllSectoresSalud_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllSectoresSalud_Response_DTO>("RAU_sp_GetAllSectoresSalud", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccComoOcurrio(RAU_EliminarEvento_ReporteAccComoOcurrio_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAccComoOcurrio", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_AlarmasOOADDTO>> RAU_LeerAlarmaOOAD(RAU_LeerAlarmaOOAD_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_AlarmasOOADDTO>("RAU_LeerAlarmaOOAD", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedica_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedica(RAU_RegistroEvento_ReporteAtnMedica_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCuidadosAcciones", item.cCuidadosAcciones, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaAtencionUrgencias", item.dFechaAtencionUrgencias, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@cHoraAtencionUrgencias", item.cHoraAtencionUrgencias, DbType.String, ParameterDirection.Input);
            parameters.Add("@bRevisionEspecialista", item.bRevisionEspecialista, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cRevisionEspecialistaDetalle", item.cRevisionEspecialistaDetalle, DbType.String, ParameterDirection.Input);
            parameters.Add("@cDiagnosticoUrgencias", item.cDiagnosticoUrgencias, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAtnMedica_Response_DTO>("RAU_RegistroEvento_ReporteAtnMedica", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaSeguimientos(RAU_EliminarEvento_ReporteAtnMedicaSeguimientos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAtnMedicaSeguimientos", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllFormasOcurrio_Response_DTO>> RAU_sp_GetAllFormasOcurrio(RAU_sp_GetAllFormasOcurrio_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllFormasOcurrio_Response_DTO>("RAU_sp_GetAllFormasOcurrio", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllActividades_Response_DTO>> RAU_sp_GetAllActividades(RAU_sp_GetAllActividades_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllActividades_Response_DTO>("RAU_sp_GetAllActividades", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_Response_DTO>> RAU_RegistroEvento_ReporteSospMaltratoTipoLesion(RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveTipoLesion", item.iCveTipoLesion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_Response_DTO>("RAU_RegistroEvento_ReporteSospMaltratoTipoLesion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSeguimientoUNO(RAU_EliminarEvento_ReporteSeguimientoUNO_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteSeguimientoUNO", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllConsecuencias_Response_DTO>> RAU_sp_GetAllConsecuencias(RAU_sp_GetAllConsecuencias_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllConsecuencias_Response_DTO>("RAU_sp_GetAllConsecuencias", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_RegistroEvento_ReporteSospMaltrato_Response_DTO>> RAU_RegistroEvento_ReporteSospMaltrato(RAU_RegistroEvento_ReporteSospMaltrato_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cSospMaltratoDescripcionClinica", item.cSospMaltratoDescripcionClinica, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteSospMaltrato_Response_DTO>("RAU_RegistroEvento_ReporteSospMaltrato", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllEstatus_Response_DTO>> RAU_sp_GetAllEstatus(RAU_sp_GetAllEstatus_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllEstatus_Response_DTO>("RAU_sp_GetAllEstatus", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAccAgente(RAU_EliminarEvento_ReporteAccAgente_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAccAgente", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllClasificaciones_Response_DTO>> RAU_sp_GetAllClasificaciones(RAU_sp_GetAllClasificaciones_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllClasificaciones_Response_DTO>("RAU_sp_GetAllClasificaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSospMaltratoAgresor(RAU_EliminarEvento_ReporteSospMaltratoAgresor_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteSospMaltratoAgresor", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_ReporteAccComoOcurrio_Response_DTO>> RAU_RegistroEvento_ReporteAccComoOcurrio(RAU_RegistroEvento_ReporteAccComoOcurrio_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveFormaOcurrio", item.iCveFormaOcurrio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAccComoOcurrio_Response_DTO>("RAU_RegistroEvento_ReporteAccComoOcurrio", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllProfesionalesSalud_Response_DTO>> RAU_sp_GetAllProfesionalesSalud(RAU_sp_GetAllProfesionalesSalud_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllProfesionalesSalud_Response_DTO>("RAU_sp_GetAllProfesionalesSalud", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_AlarmasOOAD_Verificacion(RAU_AlarmasOOAD_Verificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_AlarmasOOAD_Verificacion", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetNotificacionDetalle_Response_DTO>> RAU_sp_GetNotificacionDetalle(RAU_sp_GetNotificacionDetalle_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetNotificacionDetalle_Response_DTO>("RAU_sp_GetNotificacionDetalle", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedica(RAU_EliminarEvento_ReporteAtnMedica_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAtnMedica", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_RegistroEvento_ReporteAtnMedicaSecSalud_Response_DTO>> RAU_RegistroEvento_ReporteAtnMedicaSecSalud(RAU_RegistroEvento_ReporteAtnMedicaSecSalud_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSectorSalud", item.iCveSectorSalud, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPrioridad", item.iPrioridad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleOtro", item.cDetalleOtro, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveNivelAtencion", item.iCveNivelAtencion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDetalleNivelAtencion", item.cDetalleNivelAtencion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_RegistroEvento_ReporteAtnMedicaSecSalud_Response_DTO>("RAU_RegistroEvento_ReporteAtnMedicaSecSalud", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllAgresores_Response_DTO>> RAU_sp_GetAllAgresores(RAU_sp_GetAllAgresores_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllAgresores_Response_DTO>("RAU_sp_GetAllAgresores", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes(RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro ?? item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<RAU_AlarmasGuard_Verificacion_Response_DTO> RAU_AlarmasGuard_Verificacion(RAU_AlarmasGuard_Verificacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryFirstOrDefaultAsync<RAU_AlarmasGuard_Verificacion_Response_DTO>("RAU_AlarmasGuard_Verificacion", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<bool> RAU_EliminarEvento_ReporteAtnMedicaProfSalud(RAU_EliminarEvento_ReporteAtnMedicaProfSalud_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("RAU_EliminarEvento_ReporteAtnMedicaProfSalud", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<RAU_sp_GetAllNivelesAtencion_Response_DTO>> RAU_sp_GetAllNivelesAtencion(RAU_sp_GetAllNivelesAtencion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllNivelesAtencion_Response_DTO>("RAU_sp_GetAllNivelesAtencion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<VW_RAU_ObservacionesDTO>> RAU_sp_GetAllObservaciones(VW_RAU_ObservacionesDTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VW_RAU_ObservacionesDTO>("RAU_sp_GetAllObservaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteACCAgente_ResponseDTO>> RAU_LeerLista_ReporteACCAgente(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteACCAgente_ResponseDTO>("RAU_LeerLista_ReporteACCAgente", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteACCComoOcurrio_ResponseDTO>> RAU_LeerLista_ReporteACCComoOcurrio(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteACCComoOcurrio_ResponseDTO>("RAU_LeerLista_ReporteACCComoOcurrio", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteACCConsecuencia_ResponseDTO>> RAU_LeerLista_ReporteACCConsecuencia(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteACCConsecuencia_ResponseDTO>("RAU_LeerLista_ReporteACCConsecuencia", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteACCSitAnatLes_ResponseDTO>> RAU_LeerLista_ReporteACCSitAnatLes(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteACCSitAnatLes_ResponseDTO>("RAU_LeerLista_ReporteACCSitAnatLes", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedicaIndicaciones_ResponseDTO>> RAU_LeerLista_ReporteAtnMedicaIndicaciones(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteAtnMedicaIndicaciones_ResponseDTO>("RAU_LeerLista_ReporteAtnMedicaIndicaciones", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedicaProfSalud_ResponseDTO>> RAU_LeerLista_ReporteAtnMedicaProfSalud(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteAtnMedicaProfSalud_ResponseDTO>("RAU_LeerLista_ReporteAtnMedicaProfSalud", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedicaSecSalud_ResponseDTO>> RAU_LeerLista_ReporteAtnMedicaSecSalud(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteAtnMedicaSecSalud_ResponseDTO>("RAU_LeerLista_ReporteAtnMedicaSecSalud", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteSS_ResponseDTO>> RAU_LeerLista_ReporteSS(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteSS_ResponseDTO>("RAU_LeerLista_ReporteSS", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteSospMaltratoAgresor_ResponseDTO>> RAU_LeerLista_ReporteSospMaltratoAgresor(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteSospMaltratoAgresor_ResponseDTO>("RAU_LeerLista_ReporteSospMaltratoAgresor", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteSospMaltratoSitAnatLes_ResponseDTO>> RAU_LeerLista_ReporteSospMaltratoSitAnatLes(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteSospMaltratoSitAnatLes_ResponseDTO>("RAU_LeerLista_ReporteSospMaltratoSitAnatLes", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteSospMaltratoTipoLesion_ResponseDTO>> RAU_LeerLista_ReporteSospMaltratoTipoLesion(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteSospMaltratoTipoLesion_ResponseDTO>("RAU_LeerLista_ReporteSospMaltratoTipoLesion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteSeguimientos_ResponseDTO>> RAU_LeerLista_ReporteSeguimientos(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteSeguimientos_ResponseDTO>("RAU_LeerLista_ReporteSeguimientos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteAtnMedica_ResponseDTO>> RAU_Leer_ReporteAtnMedica(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteAtnMedica_ResponseDTO>("RAU_LeerLista_ReporteAtnMedica", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteCierre_ResponseDTO>> RAU_LeerLista_ReporteCierre(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteCierre_ResponseDTO>("RAU_LeerLista_ReporteCierre", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_LeerLista_ReporteCierreComplicacion_ResponseDTO>> RAU_LeerLista_ReporteCierreComplicacion(RAU_FiltroCve_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRAUNotificacion", item.iCveRAUNotificacion, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_LeerLista_ReporteCierreComplicacion_ResponseDTO>("RAU_LeerLista_ReporteCierreComplicacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<VW_RAU_EventosDTO>> LeerListaEventos_OOAD_ACTIVOS(RAU_sp_GetEventosOOAD_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@iPage", item.iPage ?? 0, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iPageSize", item.iPageSize ?? 100, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaIdentificacion", item.dFechaIdentificacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iCveClasificacion", item.iCveClasificacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iConsecutivoGuarderia", item.iConsecutivoGuarderia, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iAnio", item.iAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iConsecutivoGuarderiaXAnio", item.iConsecutivoGuarderiaXAnio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveSala", item.iCveSala, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bMas60Dias", item.bMas60Dias ?? false, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cSortColumn", item.cSortColumn, DbType.AnsiString, size: 50);
            parameters.Add("@cSortDirection", item.cSortDirection, DbType.AnsiString, size: 4);

            var result = await _dbConnection.QueryAsync<VW_RAU_EventosDTO>("RAU_sp_GetEventosOOAD", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<RAU_sp_GetAllDiagnosticoUnificado_Response_DTO>> RAU_sp_GetAllDiagnosticoUnificado(RAU_sp_GetAllDiagnosticoUnificado_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bActivosOnly", item.bActivosOnly, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<RAU_sp_GetAllDiagnosticoUnificado_Response_DTO>("RAU_sp_GetAllDiagnosticoUnificado", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }
    }
}
