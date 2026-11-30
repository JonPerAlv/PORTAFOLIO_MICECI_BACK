using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class GENRepository : IGENRepository
    {
        private readonly IDbConnection _dbConnection;

        public GENRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> GEN_NinoUnidad_Eliminar(GEN_NinoUnidad_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_NinoUnidad_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_NinoUnidad_Crear(GEN_NinoUnidad_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatEstatusNino", item.iCveCatEstatusNino, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDiagnosticoIngreso", item.cDiagnosticoIngreso, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaIngreso", item.dFechaIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaBaja", item.dFechaBaja, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_NinoUnidad_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_Unidad_Crear(GEN_Unidad_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cRazonSocial", item.cRazonSocial, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatusUnidad", item.iCveEstatusUnidad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaInicioOperacion", item.dFechaInicioOperacion, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Unidad_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_Persona_Actualizar(GEN_Persona_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPrimerApellido", item.cPrimerApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@cSegundoApellido", item.cSegundoApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombre", item.cNombre, DbType.String, ParameterDirection.Input);
            parameters.Add("@bCURPCorrecta", item.bCURPCorrecta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bCurpValida", item.bCurpValida, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Persona_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_Usuario_Verificar2FA(GEN_Usuario_Verificar2FA_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCodigo", item.cCodigo, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Usuario_Verificar2FA", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_Usuario_ResetPasswordAdmin(GEN_Usuario_ResetPasswordAdmin_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cPasswordNuevo", item.cPasswordNuevo, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioAdmin", item.iCveUsuarioAdmin, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Usuario_ResetPasswordAdmin", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_RolOperacion_Crear(GEN_RolOperacion_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRolOperacion", item.iCveRolOperacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePagina", item.iCvePagina, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bAcceso", item.bAcceso, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bConsulta", item.bConsulta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bRegistro", item.bRegistro, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bActualizacion", item.bActualizacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bObservaciones", item.bObservaciones, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReportes", item.bReportes, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_RolOperacion_Crear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_Unidad_Leer_Response_DTO>> GEN_Unidad_Leer(GEN_Unidad_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatusUnidad", item.iCveEstatusUnidad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cTexto", item.cTexto, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Unidad_Leer_Response_DTO>("GEN_Unidad_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_UsuarioAcceso_Registrar(GEN_UsuarioAcceso_Registrar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_UsuarioAcceso_Registrar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<VW_PersonalUnidadesDTO>> GEN_PersonalUnidad_Leer(GEN_PersonalUnidad_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VW_PersonalUnidadesDTO>("GEN_PersonalUnidad_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_UnidadDomicilio_Actualizar_Response_DTO>> GEN_UnidadDomicilio_Actualizar(GEN_UnidadDomicilio_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCalle", item.cCalle, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNumeroExterior", item.cNumeroExterior, DbType.String, ParameterDirection.Input);
            parameters.Add("@cColonia", item.cColonia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCodigoPostal", item.cCodigoPostal, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNumeroTelefonico", item.cNumeroTelefonico, DbType.String, ParameterDirection.Input);
            parameters.Add("@fLatitud", item.fLatitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@fLongitud", item.fLongitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_UnidadDomicilio_Actualizar_Response_DTO>("GEN_UnidadDomicilio_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_Persona_Leer_Response_DTO>> GEN_Persona_LeerPorCURP(GEN_Persona_LeerPorCURP_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Persona_Leer_Response_DTO>("GEN_Persona_LeerPorCURP", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_Persona_Eliminar(GEN_Persona_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Persona_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_Unidad_Actualizar_Response_DTO>> GEN_Unidad_Actualizar(GEN_Unidad_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveLocalidad", item.cCveLocalidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveEsquema", item.cCveEsquema, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveNumeroUnidad", item.cCveNumeroUnidad, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveTurno", item.cCveTurno, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombreGuarderia", item.cNombreGuarderia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cRazonSocial", item.cRazonSocial, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveEstatusUnidad", item.iCveEstatusUnidad, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaInicioOperacion", item.dFechaInicioOperacion, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaFinOperacion", item.dFechaFinOperacion, DbType.DateTime, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Unidad_Actualizar_Response_DTO>("GEN_Unidad_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_Usuario_ListarPorDelegacion_Response_DTO>> GEN_Usuario_ListarPorDelegacion(GEN_Usuario_ListarPorDelegacion_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bTodos", item.bTodos, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Usuario_ListarPorDelegacion_Response_DTO>("GEN_Usuario_ListarPorDelegacion", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_PersonalUnidad_Crear_Response_DTO>> GEN_PersonalUnidad_Crear(GEN_PersonalUnidad_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatEstatusPersonal", item.iCveCatEstatusPersonal, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatPuesto", item.iCveCatPuesto ?? 1, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_PersonalUnidad_Crear_Response_DTO>("GEN_PersonalUnidad_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_PersonalUnidad_Eliminar(GEN_PersonalUnidad_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_PersonalUnidad_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_Persona_Crear_Response_DTO>> GEN_Persona_Crear(GEN_Persona_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.InputOutput);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPrimerApellido", item.cPrimerApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@cSegundoApellido", item.cSegundoApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombre", item.cNombre, DbType.String, ParameterDirection.Input);
            parameters.Add("@bCURPCorrecta", item.bCURPCorrecta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bCurpValida", item.bCurpValida, DbType.Boolean, ParameterDirection.Input);
            
            var result = (await _dbConnection.QueryAsync<GEN_Persona_Crear_Response_DTO>("GEN_Persona_Crear", parameters, commandType: CommandType.StoredProcedure)).ToList();
            int outId = parameters.Get<int?>("@iCveRegistroPersona") ?? 0;
            
            if (result.Count == 0 && outId > 0)
            {
                result.Add(new GEN_Persona_Crear_Response_DTO { iCveRegistroPersona = outId });
            }
            else if (result.Count > 0 && result[0].iCveRegistroPersona <= 0 && outId > 0)
            {
                result[0].iCveRegistroPersona = outId;
            }
            return result;
        }

        public async Task<List<VW_NinosUnidadesDTO>> GEN_NinoUnidad_Leer(GEN_NinoUnidad_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VW_NinosUnidadesDTO>("GEN_NinoUnidad_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_AuditoriaNombreSP_Response_DTO>> GEN_AuditoriaNombreSP()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<GEN_AuditoriaNombreSP_Response_DTO>("GEN_AuditoriaNombreSP", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_PersonalUnidad_Actualizar(GEN_PersonalUnidad_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatEstatusPersonal", item.iCveCatEstatusPersonal, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatPuesto", item.iCveCatPuesto, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_PersonalUnidad_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_Usuario_Login(GEN_Usuario_Login_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cUsuario", item.cUsuario, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPassword", item.cPassword, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Usuario_Login", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_Persona_Leer_Response_DTO>> GEN_Persona_Leer(GEN_Persona_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCURP", item.cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombre", item.cNombre, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPrimerApellido", item.cPrimerApellido, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Persona_Leer_Response_DTO>("GEN_Persona_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_PasswordMigrar(GEN_PasswordMigrar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iLote", item.iLote, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_PasswordMigrar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_UnidadDomicilio_Leer_Response_DTO>> GEN_UnidadDomicilio_Leer(GEN_UnidadDomicilio_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bSoloActivo", item.bSoloActivo, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_UnidadDomicilio_Leer_Response_DTO>("GEN_UnidadDomicilio_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_RolOperacion_Actualizar(GEN_RolOperacion_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRolOperacion", item.iCveRolOperacion, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bAcceso", item.bAcceso, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bConsulta", item.bConsulta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bRegistro", item.bRegistro, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bActualizacion", item.bActualizacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bObservaciones", item.bObservaciones, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReportes", item.bReportes, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_RolOperacion_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_AuditoriaLogin(GEN_AuditoriaLogin_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@dFechaDesde", item.dFechaDesde, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaHasta", item.dFechaHasta, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@iTopN", item.iTopN, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_AuditoriaLogin", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_Unidad_Eliminar_Response_DTO>> GEN_Unidad_Eliminar(GEN_Unidad_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Unidad_Eliminar_Response_DTO>("GEN_Unidad_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_UnidadDomicilio_Crear_Response_DTO>> GEN_UnidadDomicilio_Crear(GEN_UnidadDomicilio_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveMunicipio", item.iCveMunicipio, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cCalle", item.cCalle, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNumeroExterior", item.cNumeroExterior, DbType.String, ParameterDirection.Input);
            parameters.Add("@cColonia", item.cColonia, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCodigoPostal", item.cCodigoPostal, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCodigoPostalSEPOMEX", item.cCodigoPostalSEPOMEX, DbType.String, ParameterDirection.Input);
            parameters.Add("@cEsquina", item.cEsquina, DbType.String, ParameterDirection.Input);
            parameters.Add("@cEntreCalle", item.cEntreCalle, DbType.String, ParameterDirection.Input);
            parameters.Add("@cYCalle", item.cYCalle, DbType.String, ParameterDirection.Input);
            parameters.Add("@cMunicipio_Demarcacion", item.cMunicipio_Demarcacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNumeroTelefonico", item.cNumeroTelefonico, DbType.String, ParameterDirection.Input);
            parameters.Add("@fLatitud", item.fLatitud, DbType.Double, ParameterDirection.Input);
            parameters.Add("@fLongitud", item.fLongitud, DbType.Double, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_UnidadDomicilio_Crear_Response_DTO>("GEN_UnidadDomicilio_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_UsuarioGuarderia_Reactivar_Response_DTO>> GEN_UsuarioGuarderia_Reactivar(GEN_UsuarioGuarderia_Reactivar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_UsuarioGuarderia_Reactivar_Response_DTO>("GEN_UsuarioGuarderia_Reactivar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<GEN_Usuario_Leer_Response_DTO>> GEN_Usuario_Leer(GEN_Usuario_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_Usuario_Leer_Response_DTO>("GEN_Usuario_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_RolOperacion_Eliminar(GEN_RolOperacion_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRolOperacion", item.iCveRolOperacion, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_RolOperacion_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> GEN_NinoUnidad_Actualizar(GEN_NinoUnidad_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatEstatusNino", item.iCveCatEstatusNino, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDiagnosticoIngreso", item.cDiagnosticoIngreso, DbType.String, ParameterDirection.Input);
            parameters.Add("@dFechaIngreso", item.dFechaIngreso, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@dFechaBaja", item.dFechaBaja, DbType.DateTime, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_NinoUnidad_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<GEN_UnidadDomicilio_Eliminar_Response_DTO>> GEN_UnidadDomicilio_Eliminar(GEN_UnidadDomicilio_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<GEN_UnidadDomicilio_Eliminar_Response_DTO>("GEN_UnidadDomicilio_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> GEN_Usuario_CambiarPassword(GEN_Usuario_CambiarPassword_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cPasswordActual", item.cPasswordActual, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPasswordNuevo", item.cPasswordNuevo, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_Usuario_CambiarPassword", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<CatPuestoDTO>> GEN_CatPuesto_Leer(GEN_CatPuesto_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@bSoloActivos", item?.bSoloActivos ?? false, DbType.Boolean, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<CatPuestoDTO>("GEN_CatPuesto_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<int> GEN_CatPuesto_Crear(GEN_CatPuesto_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cDescPuesto", item.cDescPuesto, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo ?? true, DbType.Boolean, ParameterDirection.Input);
            var id = await _dbConnection.ExecuteScalarAsync<int>("GEN_CatPuesto_Crear", parameters, commandType: CommandType.StoredProcedure);
            return id;
        }

        public async Task<bool> GEN_CatPuesto_Actualizar(GEN_CatPuesto_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveCatPuesto", item.iCveCatPuesto, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cDescPuesto", item.cDescPuesto, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("GEN_CatPuesto_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }
    }
}
