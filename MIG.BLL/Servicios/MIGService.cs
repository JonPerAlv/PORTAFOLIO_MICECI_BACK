using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class MIGService : IMIGService
    {
        private readonly IMIGRepository _repo;
        private readonly Microsoft.Extensions.Configuration.IConfiguration _config;
        private readonly IDbConnection _dbConnection;
        private readonly ICacheService _cache;

        public MIGService(IMIGRepository repo, Microsoft.Extensions.Configuration.IConfiguration config, IDbConnection dbConnection, ICacheService cache)
        {
            _repo = repo;
            _config = config;
            _dbConnection = dbConnection;
            _cache = cache;
        }

        public async Task<List<MIG_Usuarios_GenerarCodigo2FA_Response_DTO>> MIG_Usuarios_GenerarCodigo2FA(MIG_Usuarios_GenerarCodigo2FA_DTO item)
        {
            return await _repo.MIG_Usuarios_GenerarCodigo2FA(item);
        }

        public async Task<List<MIG_Usuarios_Bloquear_Response_DTO>> MIG_Usuarios_Bloquear(MIG_Usuarios_Bloquear_DTO item)
        {
            return await _repo.MIG_Usuarios_Bloquear(item);
        }

        public async Task<bool> MIG_Usuarios_Eliminar(MIG_Usuarios_Eliminar_DTO item)
        {
            return await _repo.MIG_Usuarios_Eliminar(item);
        }

        public async Task<List<MIG_Usuarios_ListarBloqueados_Response_DTO>> MIG_Usuarios_ListarBloqueados()
        {
            return await _repo.MIG_Usuarios_ListarBloqueados();
        }

        public async Task<List<MIG_UsuariosAcceso_Leer_Response_DTO>> MIG_UsuariosAcceso_Leer(MIG_UsuariosAcceso_Leer_DTO item)
        {
            return await _repo.MIG_UsuariosAcceso_Leer(item);
        }

        public async Task<bool> MIG_UsuariosAcceso_Registro(MIG_UsuariosAcceso_Registro_DTO item)
        {
            return await _repo.MIG_UsuariosAcceso_Registro(item);
        }

        public async Task<bool> MIG_Usuarios_Actualizar(MIG_Usuarios_Actualizar_DTO item)
        {
            return await _repo.MIG_Usuarios_Actualizar(item);
        }

        public async Task<List<MIG_Usuarios_Crear_Response_DTO>> MIG_Usuarios_Crear(MIG_Usuarios_Crear_DTO item)
        {
            return await _repo.MIG_Usuarios_Crear(item);
        }

        public async Task<List<MIG_Usuarios_Configurar2FA_Response_DTO>> MIG_Usuarios_Configurar2FA(MIG_Usuarios_Configurar2FA_DTO item)
        {
            return await _repo.MIG_Usuarios_Configurar2FA(item);
        }

        public async Task<List<MIG_Usuarios_Desbloquear_Response_DTO>> MIG_Usuarios_Desbloquear(MIG_Usuarios_Desbloquear_DTO item)
        {
            return await _repo.MIG_Usuarios_Desbloquear(item);
        }

        public async Task<MIG_Usuarios_Login_Response_DTO> MIG_Usuarios_Login(MIG_Usuarios_Login_DTO item)
        {
            var result = await _repo.MIG_Usuarios_Login(item);
            if (result != null && result.iCveUsuario > 0)
            {
                result.token = MIG.Utility.JWT.generarToken(result.iCveUsuario, result.cUsuario, result.cEmail, _config, result.iCveRol, result.cCveDelegacion, result.cNombrePersona);
            }
            return result;
        }

        public async Task<List<VW_MIG_RolesPermisosDTO>?> LeerRolPermisos(int iCveRol)
        {
            return await _repo.LeerRolPermisos(iCveRol);
        }

        public async Task<bool> VerificarConexionAPIAsync()
        {
            return await Task.FromResult(true);
        }

        public async Task<bool> VerificarConexionBD()
        {
            return await _repo.VerificarConexionBD();

          
        }

                public async Task<PagedResultDTO<MIG_Usuarios_AdminListar_Paginado_Item_DTO>> MIG_Usuarios_AdminListar_Paginado(MIG_Usuarios_AdminListar_Paginado_DTO item)
        {
            return await _repo.MIG_Usuarios_AdminListar_Paginado(item);
        }

        public async Task<List<MIG_Usuarios_AdminListar_Response_DTO>> MIG_Usuarios_AdminListar()
        {
            return await _repo.MIG_Usuarios_AdminListar();
        }

        public async Task<bool> MIG_Usuarios_AdminResetPassword(MIG_Usuarios_AdminResetPassword_DTO item)
        {
            return await _repo.MIG_Usuarios_AdminResetPassword(item);
        }

        public async Task<bool> MIG_Usuarios_AdminReactivar(MIG_Usuarios_AdminReactivar_DTO item)
        {
            return await _repo.MIG_Usuarios_AdminReactivar(item);
        }

        public async Task<List<MIG_Usuarios_AdminListar_Filtrado_Response_DTO>> MIG_Usuarios_AdminListar_Filtrado(MIG_Usuarios_AdminListar_Filtrado_DTO item)
        {
            return await _repo.MIG_Usuarios_AdminListar_Filtrado(item);
        }

        public async Task<bool> MIG_Usuarios_AdminDesbloquearYResetear(MIG_Usuarios_AdminDesbloquearYResetear_DTO item)
        {
            return await _repo.MIG_Usuarios_AdminDesbloquearYResetear(item);
        }

        public async Task<bool> MIG_RolOperacion_GuardarPermisos(MIG_RolOperacion_GuardarPermisos_DTO item)
        {
            return await _repo.MIG_RolOperacion_GuardarPermisos(item);
        }

        public async Task<List<MIG_CatPagina_Listar_Response_DTO>> MIG_CatPagina_Listar(MIG_CatPagina_Listar_DTO item)
        {
            return await _repo.MIG_CatPagina_Listar(item);
        }

        public async Task<int> MIG_CatPagina_Guardar(MIG_CatPagina_Guardar_DTO item)
        {
            return await _repo.MIG_CatPagina_Guardar(item);
        }

        public async Task<List<object>> MIG_CatRol_Listar()
        {
            return await _cache.GetOrCreateAsync("MIG_CatRol_Listar", async () =>
            {
                var roles = await Dapper.SqlMapper.QueryAsync(
                    _dbConnection,
                    "MIG_sp_CatRol_Listar",
                    commandType: CommandType.StoredProcedure
                );
                return roles.Cast<object>().ToList();
            }, TimeSpan.FromHours(4));
        }

        public async Task<int> MIG_CatRol_Crear(MIG_CatRolDTO item)
        {
            var res = await _repo.MIG_CatRol_Crear(item);
            _cache.Remove("MIG_CatRol_Listar");
            return res;
        }

        public async Task<bool> MIG_CatRol_Actualizar(MIG_CatRolDTO item)
        {
            var res = await _repo.MIG_CatRol_Actualizar(item);
            _cache.Remove("MIG_CatRol_Listar");
            return res;
        }

        public async Task<int> MIG_CatRol_Clonar(MIG_CatRol_Clonar_DTO item)
        {
            var res = await _repo.MIG_CatRol_Clonar(item);
            _cache.Remove("MIG_CatRol_Listar");
            return res;
        }

        public async Task<MIG_AvisoPrivacidad_Response_DTO?> MIG_AvisoPrivacidad_ConsultarVigente(int? iCveUnica, int? iCveUsuario = null)
        {
            return await _repo.MIG_AvisoPrivacidad_ConsultarVigente(iCveUnica, iCveUsuario);
        }

        public async Task<MIG_AvisoPrivacidad_Response_DTO?> MIG_AvisoPrivacidad_RegistrarFirma(MIG_AvisoPrivacidad_Registrar_DTO item)
        {
            if (string.IsNullOrWhiteSpace(item.cCurpDirectora))
                throw new ArgumentException("El CURP de la persona firmante es obligatorio.");

            if (string.IsNullOrWhiteSpace(item.cNombreDirectora))
                throw new ArgumentException("El Nombre completo de la persona firmante es obligatorio.");

            // Sanitizar y validar CURP (18 caracteres)
            item.cCurpDirectora = item.cCurpDirectora.Trim().ToUpper();
            item.cNombreDirectora = item.cNombreDirectora.Trim().ToUpper();

            if (!System.Text.RegularExpressions.Regex.IsMatch(item.cCurpDirectora, @"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$"))
                throw new ArgumentException("El formato del CURP es invÃ¡lido (debe cumplir el estÃ¡ndar oficial de 18 caracteres).");

            // Generar huella digital SHA-256 para el sello de acuse de firma
            var rawString = $"{item.iCveUsuario}|{item.iCveUnica ?? 0}|{item.cCurpDirectora}|{DateTime.UtcNow:yyyyMMddHHmmss}|{item.cVersionAviso ?? "1.0"}";
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(rawString);
            var hashBytes = sha256.ComputeHash(bytes);
            var hashString = Convert.ToHexString(hashBytes);

            return await _repo.MIG_AvisoPrivacidad_RegistrarFirma(item, hashString);
        }

        public async Task<List<MIG_AvisoPrivacidad_Response_DTO>> MIG_AvisoPrivacidad_ConsultarHistorico(int? iCveUnica, int? iCveUsuario = null)
        {
            return await _repo.MIG_AvisoPrivacidad_ConsultarHistorico(iCveUnica, iCveUsuario);
        }

        public async Task<List<MIG_AvisoPrivacidad_Monitoreo_Response_DTO>> MIG_AvisoPrivacidad_MonitoreoGuarderias(MIG_AvisoPrivacidad_Monitoreo_DTO item)
        {
            return await _repo.MIG_AvisoPrivacidad_MonitoreoGuarderias(item);
        }

        public async Task<List<MIG_AvisoPrivacidad_AdminListarUsuarios_Response_DTO>> MIG_AvisoPrivacidad_AdminListarUsuarios(MIG_AvisoPrivacidad_AdminListarUsuarios_DTO item)
        {
            return await _repo.MIG_AvisoPrivacidad_AdminListarUsuarios(item);
        }

        public async Task<int> Incidencias_Registrar(MIG_IncidenciaCrear_DTO item)
        {
            return await _repo.Incidencias_Registrar(item);
        }

        public async Task<IEnumerable<MIG_Incidencia_DTO>> Incidencias_Listar(string estatus, string modulo)
        {
            return await _repo.Incidencias_Listar(estatus, modulo);
        }

        public async Task<bool> Incidencias_Actualizar(MIG_IncidenciaActualizar_DTO item)
        {
            return await _repo.Incidencias_Actualizar(item);
        }
    }
}