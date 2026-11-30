using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class MIGRepository : IMIGRepository
    {
        private readonly IDbConnection _dbConnection;

        public MIGRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<List<MIG_Usuarios_GenerarCodigo2FA_Response_DTO>> MIG_Usuarios_GenerarCodigo2FA(MIG_Usuarios_GenerarCodigo2FA_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_GenerarCodigo2FA_Response_DTO>("MIG_Usuarios_GenerarCodigo2FA", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_Usuarios_Bloquear_Response_DTO>> MIG_Usuarios_Bloquear(MIG_Usuarios_Bloquear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioAdmin", item.iCveUsuarioAdmin, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_Bloquear_Response_DTO>("MIG_Usuarios_Bloquear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> MIG_Usuarios_Eliminar(MIG_Usuarios_Eliminar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("MIG_Usuarios_Eliminar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<MIG_Usuarios_ListarBloqueados_Response_DTO>> MIG_Usuarios_ListarBloqueados()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_ListarBloqueados_Response_DTO>("MIG_Usuarios_ListarBloqueados", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_UsuariosAcceso_Leer_Response_DTO>> MIG_UsuariosAcceso_Leer(MIG_UsuariosAcceso_Leer_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistro", item.iCveRegistro, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_UsuariosAcceso_Leer_Response_DTO>("MIG_UsuariosAcceso_Leer", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> MIG_UsuariosAcceso_Registro(MIG_UsuariosAcceso_Registro_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("MIG_UsuariosAcceso_Registro", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> MIG_Usuarios_Actualizar(MIG_Usuarios_Actualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cUsuario", item.cUsuario, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPassword", item.cPassword, DbType.String, ParameterDirection.Input);
            parameters.Add("@cEmail", item.cEmail, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombrePersona", item.cNombrePersona, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("MIG_Usuarios_Actualizar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<MIG_Usuarios_Crear_Response_DTO>> MIG_Usuarios_Crear(MIG_Usuarios_Crear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cUsuario", item.cUsuario, DbType.String, ParameterDirection.Input);
            parameters.Add("@cPassword", item.cPassword, DbType.String, ParameterDirection.Input);
            parameters.Add("@cEmail", item.cEmail, DbType.String, ParameterDirection.Input);
            parameters.Add("@cNombrePersona", item.cNombrePersona, DbType.String, ParameterDirection.Input);
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.String, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_Crear_Response_DTO>("MIG_Usuarios_Crear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_Usuarios_Configurar2FA_Response_DTO>> MIG_Usuarios_Configurar2FA(MIG_Usuarios_Configurar2FA_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@activar", item.activar, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioAdmin", item.iCveUsuarioAdmin, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_Configurar2FA_Response_DTO>("MIG_Usuarios_Configurar2FA", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_Usuarios_Desbloquear_Response_DTO>> MIG_Usuarios_Desbloquear(MIG_Usuarios_Desbloquear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuarioAdmin", item.iCveUsuarioAdmin, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_Desbloquear_Response_DTO>("MIG_Usuarios_Desbloquear", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<MIG_Usuarios_Login_Response_DTO> MIG_Usuarios_Login(MIG_Usuarios_Login_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cUsuario", item.cUsuario, DbType.AnsiString, ParameterDirection.Input, 200);
            parameters.Add("@cPassword", item.cPassword, DbType.AnsiString, ParameterDirection.Input, 200);
            parameters.Add("@cCodigo2FA", item.cCodigo2FA, DbType.AnsiString, ParameterDirection.Input, 10);
            var result = await _dbConnection.QueryFirstOrDefaultAsync<MIG_Usuarios_Login_Response_DTO>("MIG_Usuarios_Login", parameters, commandType: CommandType.StoredProcedure);
            return result;
        }

        public async Task<List<VW_MIG_RolesPermisosDTO>?> LeerRolPermisos(int iCveRol)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRol", iCveRol, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<VW_MIG_RolesPermisosDTO>("MIG_LeerRolPermisos", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> VerificarConexionBD()
        {
            try
            {
                var result = await _dbConnection.QueryFirstOrDefaultAsync<int>("MIG_VerificarConexionBD", commandType: CommandType.StoredProcedure);
                return result == 1;
            }
            catch (Exception)
            {
                return false;
            }
        }

                public async Task<PagedResultDTO<MIG_Usuarios_AdminListar_Paginado_Item_DTO>> MIG_Usuarios_AdminListar_Paginado(MIG_Usuarios_AdminListar_Paginado_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_iPagina", item.Pagina, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iRegistrosPorPagina", item.RegistrosPorPagina, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 10);
            parameters.Add("@p_iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_iCveEstatus", item.iCveEstatus, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@p_cTextoBusqueda", item.cTextoBusqueda, DbType.AnsiString, ParameterDirection.Input, 200);
            parameters.Add("@p_cOrdenColumna", item.cOrdenColumna ?? "cUsuario", DbType.AnsiString, ParameterDirection.Input, 50);
            parameters.Add("@p_cOrdenDir", item.cOrdenDir ?? "ASC", DbType.AnsiString, ParameterDirection.Input, 4);

            var queryResult = (await _dbConnection.QueryAsync<MIG_Usuarios_AdminListar_Paginado_Item_DTO>(
                "MIG_Usuarios_AdminListar_Paginado",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            int total = queryResult.Count > 0 ? queryResult[0].TotalRegistros : 0;
            int totalPaginas = item.RegistrosPorPagina > 0 ? (int)Math.Ceiling((double)total / item.RegistrosPorPagina) : 0;

            return new PagedResultDTO<MIG_Usuarios_AdminListar_Paginado_Item_DTO>
            {
                Total = total,
                Pagina = item.Pagina,
                RegistrosPorPagina = item.RegistrosPorPagina,
                TotalPaginas = totalPaginas,
                Items = queryResult
            };
        }

        public async Task<List<MIG_Usuarios_AdminListar_Response_DTO>> MIG_Usuarios_AdminListar()
        {
            var parameters = new DynamicParameters();
            var result = await _dbConnection.QueryAsync<MIG_Usuarios_AdminListar_Response_DTO>("MIG_Usuarios_AdminListar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> MIG_Usuarios_AdminResetPassword(MIG_Usuarios_AdminResetPassword_DTO item)
        {
            var selectParams = new DynamicParameters();
            selectParams.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var cUsuario = await _dbConnection.QueryFirstOrDefaultAsync<string>("MIG_Usuarios_ObtenerUsuarioPorId", selectParams, commandType: CommandType.StoredProcedure);
            if (string.IsNullOrEmpty(cUsuario)) throw new Exception("El usuario no existe");

            string passwordHash = MIG.Utility.Encrypt.GetSHA256(cUsuario);

            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cPassword", passwordHash, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("MIG_Usuarios_AdminResetPassword", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> MIG_Usuarios_AdminReactivar(MIG_Usuarios_AdminReactivar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("MIG_Usuarios_AdminReactivar", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<MIG_Usuarios_AdminListar_Filtrado_Response_DTO>> MIG_Usuarios_AdminListar_Filtrado(MIG_Usuarios_AdminListar_Filtrado_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cTextoBusqueda", item.cTextoBusqueda, DbType.AnsiString, ParameterDirection.Input, 200);
            parameters.Add("@iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);

            var result = await _dbConnection.QueryAsync<MIG_Usuarios_AdminListar_Filtrado_Response_DTO>("MIG_Usuarios_AdminListar_Filtrado", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<bool> MIG_Usuarios_AdminDesbloquearYResetear(MIG_Usuarios_AdminDesbloquearYResetear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bDesbloquear", item.bDesbloquear, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReactivar", item.bReactivar, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@cNuevaPassword", item.cNuevaPassword, DbType.AnsiString, ParameterDirection.Input, 200);

            await _dbConnection.ExecuteAsync("MIG_Usuarios_AdminDesbloquearYResetear", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> MIG_RolOperacion_GuardarPermisos(MIG_RolOperacion_GuardarPermisos_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCvePagina", item.iCvePagina, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bAcceso", item.bAcceso, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bConsulta", item.bConsulta, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bRegistro", item.bRegistro, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bActualizacion", item.bActualizacion, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bObservaciones", item.bObservaciones, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@bReportes", item.bReportes, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);

            await _dbConnection.ExecuteAsync("MIG_RolOperacion_GuardarPermisos", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<List<MIG_CatPagina_Listar_Response_DTO>> MIG_CatPagina_Listar(MIG_CatPagina_Listar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveHerramienta", item.iCveHerramienta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cTextoBusqueda", item.cTextoBusqueda, DbType.AnsiString, ParameterDirection.Input, 200);

            var result = await _dbConnection.QueryAsync<MIG_CatPagina_Listar_Response_DTO>("MIG_CatPagina_Listar", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<int> MIG_CatPagina_Guardar(MIG_CatPagina_Guardar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCvePagina", item.iCvePagina, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveHerramienta", item.iCveHerramienta, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cRuta", item.cRuta, DbType.AnsiString, ParameterDirection.Input, 200);
            parameters.Add("@cTextoMenu", item.cTextoMenu, DbType.String, ParameterDirection.Input, 200);
            parameters.Add("@bVisibleEnMenu", item.bVisibleEnMenu, DbType.Boolean, ParameterDirection.Input);
            parameters.Add("@iOrden", item.iOrden, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@bActivo", item.bActivo, DbType.Boolean, ParameterDirection.Input);

            var newId = await _dbConnection.QueryFirstOrDefaultAsync<int>("MIG_CatPagina_Guardar", parameters, commandType: CommandType.StoredProcedure);
            
            // Si es nueva pÃ¡gina, garantizar asignaciÃ³n inmediata con acceso completo al Rol 0 (SuperAdministrador)
            if (item.iCvePagina == 0 && newId > 0)
            {
                var sqlRol0 = @"
                    IF NOT EXISTS (SELECT 1 FROM MIG_RolOperacion WHERE iCveRol = 0 AND iCvePagina = @newId)
                    BEGIN
                        INSERT INTO MIG_RolOperacion (
                            iCveRol, iCvePagina, bAcceso, bConsulta, bRegistro, bActualizacion, bObservaciones, bReportes,
                            dFechaRegistro, dFechaUltimaActualizacion, iCveUsuarioRegistro, iCveUsuarioUltimaActualizacion
                        ) VALUES (
                            0, @newId, 1, 1, 1, 1, 1, 1, GETDATE(), GETDATE(), 1, 1
                        );
                    END";
                await _dbConnection.ExecuteAsync(sqlRol0, new { newId });
            }
            return newId;
        }

        public async Task<int> MIG_CatRol_Crear(MIG_CatRolDTO item)
        {
            var sql = @"
                INSERT INTO MIG_CatRol (cNombreRol, cDescripcion, bActivo)
                VALUES (@cNombreRol, @cDescripcion, @bActivo);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            var id = await _dbConnection.QueryFirstOrDefaultAsync<int>(sql, new {
                cNombreRol = item.cNombreRol,
                cDescripcion = item.cDescripcion,
                bActivo = item.bActivo
            });
            return id;
        }

        public async Task<bool> MIG_CatRol_Actualizar(MIG_CatRolDTO item)
        {
            var sql = @"
                UPDATE MIG_CatRol
                SET cNombreRol = @cNombreRol,
                    cDescripcion = @cDescripcion,
                    bActivo = @bActivo
                WHERE iCveRol = @iCveRol;";
            var filas = await _dbConnection.ExecuteAsync(sql, new {
                iCveRol = item.iCveRol,
                cNombreRol = item.cNombreRol,
                cDescripcion = item.cDescripcion,
                bActivo = item.bActivo
            });
            return filas > 0;
        }

        public async Task<int> MIG_CatRol_Clonar(MIG_CatRol_Clonar_DTO item)
        {
            var sql = @"
                INSERT INTO MIG_CatRol (cNombreRol, cDescripcion, bActivo)
                VALUES (@cNombreNuevoRol, @cDescripcion, 1);
                DECLARE @newRolId INT = SCOPE_IDENTITY();

                INSERT INTO MIG_RolOperacion (
                    iCveRol, iCvePagina, bAcceso, bConsulta, bRegistro, bActualizacion, bObservaciones, bReportes,
                    dFechaRegistro, dFechaUltimaActualizacion, iCveUsuarioRegistro, iCveUsuarioUltimaActualizacion
                )
                SELECT 
                    @newRolId, iCvePagina, bAcceso, bConsulta, bRegistro, bActualizacion, bObservaciones, bReportes,
                    GETDATE(), GETDATE(), 1, 1
                FROM MIG_RolOperacion
                WHERE iCveRol = @iCveRolOrigen;

                SELECT @newRolId;";
            var id = await _dbConnection.QueryFirstOrDefaultAsync<int>(sql, new {
                cNombreNuevoRol = item.cNombreNuevoRol,
                cDescripcion = item.cDescripcion,
                iCveRolOrigen = item.iCveRolOrigen
            });
            return id;
        }

        public async Task<MIG_AvisoPrivacidad_Response_DTO?> MIG_AvisoPrivacidad_ConsultarVigente(int? iCveUnica, int? iCveUsuario = null)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);
            return await _dbConnection.QueryFirstOrDefaultAsync<MIG_AvisoPrivacidad_Response_DTO>("SP_MIG_AvisoPrivacidad_ConsultarVigente", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<MIG_AvisoPrivacidad_Response_DTO?> MIG_AvisoPrivacidad_RegistrarFirma(MIG_AvisoPrivacidad_Registrar_DTO item, string cHashSelloDigital)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", item.iCveUsuario, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cNombreDirectora", item.cNombreDirectora, DbType.AnsiString, ParameterDirection.Input, 150);
            parameters.Add("@cCurpDirectora", item.cCurpDirectora, DbType.AnsiString, ParameterDirection.Input, 18);
            parameters.Add("@cVersionAviso", item.cVersionAviso ?? "1.0", DbType.AnsiString, ParameterDirection.Input, 10);
            parameters.Add("@cHashSelloDigital", cHashSelloDigital, DbType.AnsiString, ParameterDirection.Input, 64);
            parameters.Add("@cObservaciones", item.cObservaciones, DbType.AnsiString, ParameterDirection.Input, 300);

            return await _dbConnection.QueryFirstOrDefaultAsync<MIG_AvisoPrivacidad_Response_DTO>("SP_MIG_AvisoPrivacidad_RegistrarFirma", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<List<MIG_AvisoPrivacidad_Response_DTO>> MIG_AvisoPrivacidad_ConsultarHistorico(int? iCveUnica, int? iCveUsuario = null)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveUsuario", iCveUsuario, DbType.Int32, ParameterDirection.Input);
            var result = await _dbConnection.QueryAsync<MIG_AvisoPrivacidad_Response_DTO>("SP_MIG_AvisoPrivacidad_ConsultarHistorico", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_AvisoPrivacidad_Monitoreo_Response_DTO>> MIG_AvisoPrivacidad_MonitoreoGuarderias(MIG_AvisoPrivacidad_Monitoreo_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", string.IsNullOrWhiteSpace(item.cCveDelegacion) ? null : item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
            parameters.Add("@cEstatusFiltro", string.IsNullOrWhiteSpace(item.cEstatusFiltro) ? null : item.cEstatusFiltro, DbType.AnsiString, ParameterDirection.Input, 20);
            var result = await _dbConnection.QueryAsync<MIG_AvisoPrivacidad_Monitoreo_Response_DTO>("SP_MIG_AvisoPrivacidad_MonitoreoGuarderias", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<List<MIG_AvisoPrivacidad_AdminListarUsuarios_Response_DTO>> MIG_AvisoPrivacidad_AdminListarUsuarios(MIG_AvisoPrivacidad_AdminListarUsuarios_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cCveDelegacion", string.IsNullOrWhiteSpace(item.cCveDelegacion) ? null : item.cCveDelegacion, DbType.AnsiString, ParameterDirection.Input, 2);
            parameters.Add("@iCveRol", item.iCveRol, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@cEstatusFiltro", string.IsNullOrWhiteSpace(item.cEstatusFiltro) ? null : item.cEstatusFiltro, DbType.AnsiString, ParameterDirection.Input, 20);
            parameters.Add("@cTextoBusqueda", string.IsNullOrWhiteSpace(item.cTextoBusqueda) ? null : item.cTextoBusqueda, DbType.AnsiString, ParameterDirection.Input, 150);
            var result = await _dbConnection.QueryAsync<MIG_AvisoPrivacidad_AdminListarUsuarios_Response_DTO>("SP_MIG_AvisoPrivacidad_AdminListarUsuarios", parameters, commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public async Task<int> Incidencias_Registrar(MIG_IncidenciaCrear_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cTipoIncidencia", item.cTipoIncidencia ?? "AUTOMATICA");
            parameters.Add("@cModulo", item.cModulo ?? "General");
            parameters.Add("@cPantalla", item.cPantalla ?? "");
            parameters.Add("@cTitulo", item.cTitulo ?? "Sin título");
            parameters.Add("@cDescripcion", item.cDescripcion ?? "");
            parameters.Add("@cDetalleTecnico", item.cDetalleTecnico);
            parameters.Add("@cUsuarioReporta", item.cUsuarioReporta ?? "Sistema");
            parameters.Add("@iCveUsuario", item.iCveUsuario);
            parameters.Add("@iCveRol", item.iCveRol);
            parameters.Add("@cDescRol", item.cDescRol);
            parameters.Add("@cSeveridad", item.cSeveridad ?? "MEDIA");

            return await _dbConnection.QueryFirstOrDefaultAsync<int>(
                "SP_MIG_Incidencias_Insertar",
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60
            );
        }

        public async Task<IEnumerable<MIG_Incidencia_DTO>> Incidencias_Listar(string estatus, string modulo)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@cEstatus", estatus);
            parameters.Add("@cModulo", modulo);

            return await _dbConnection.QueryAsync<MIG_Incidencia_DTO>(
                "SP_MIG_Incidencias_Listar",
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60
            );
        }

        public async Task<bool> Incidencias_Actualizar(MIG_IncidenciaActualizar_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveIncidencia", item.iCveIncidencia);
            parameters.Add("@cEstatus", item.cEstatus ?? "RESUELTO");
            parameters.Add("@cSolucion", item.cSolucion);
            parameters.Add("@cVersionSolucion", item.cVersionSolucion);
            parameters.Add("@cUsuarioAtendio", item.cUsuarioAtendio ?? "Administrador");
            parameters.Add("@bNotificarUsuario", item.bNotificarUsuario ? 1 : 0);

            var filas = await _dbConnection.QueryFirstOrDefaultAsync<int>(
                "SP_MIG_Incidencias_Actualizar",
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60
            );
            return filas > 0;
        }
    }
}