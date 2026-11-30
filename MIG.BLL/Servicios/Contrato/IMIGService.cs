using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface IMIGService
    {
        Task<List<MIG_Usuarios_GenerarCodigo2FA_Response_DTO>> MIG_Usuarios_GenerarCodigo2FA(MIG_Usuarios_GenerarCodigo2FA_DTO item);
        Task<List<MIG_Usuarios_Bloquear_Response_DTO>> MIG_Usuarios_Bloquear(MIG_Usuarios_Bloquear_DTO item);
        Task<bool> MIG_Usuarios_Eliminar(MIG_Usuarios_Eliminar_DTO item);
        Task<bool> VerificarConexionAPIAsync();
        Task<List<MIG_Usuarios_ListarBloqueados_Response_DTO>> MIG_Usuarios_ListarBloqueados();
        Task<List<MIG_UsuariosAcceso_Leer_Response_DTO>> MIG_UsuariosAcceso_Leer(MIG_UsuariosAcceso_Leer_DTO item);
        Task<bool> MIG_UsuariosAcceso_Registro(MIG_UsuariosAcceso_Registro_DTO item);
        Task<bool> MIG_Usuarios_Actualizar(MIG_Usuarios_Actualizar_DTO item);
        Task<List<MIG_Usuarios_Crear_Response_DTO>> MIG_Usuarios_Crear(MIG_Usuarios_Crear_DTO item);
        Task<List<MIG_Usuarios_Configurar2FA_Response_DTO>> MIG_Usuarios_Configurar2FA(MIG_Usuarios_Configurar2FA_DTO item);
        Task<List<MIG_Usuarios_Desbloquear_Response_DTO>> MIG_Usuarios_Desbloquear(MIG_Usuarios_Desbloquear_DTO item);
        Task<MIG_Usuarios_Login_Response_DTO> MIG_Usuarios_Login(MIG_Usuarios_Login_DTO item);
        Task<List<VW_MIG_RolesPermisosDTO>?> LeerRolPermisos(int iCveRol);
        Task<bool> VerificarConexionBD();
        Task<List<MIG_Usuarios_AdminListar_Response_DTO>> MIG_Usuarios_AdminListar();
        Task<PagedResultDTO<MIG_Usuarios_AdminListar_Paginado_Item_DTO>> MIG_Usuarios_AdminListar_Paginado(MIG_Usuarios_AdminListar_Paginado_DTO item);
        Task<bool> MIG_Usuarios_AdminResetPassword(MIG_Usuarios_AdminResetPassword_DTO item);
        Task<bool> MIG_Usuarios_AdminReactivar(MIG_Usuarios_AdminReactivar_DTO item);
        Task<List<MIG_Usuarios_AdminListar_Filtrado_Response_DTO>> MIG_Usuarios_AdminListar_Filtrado(MIG_Usuarios_AdminListar_Filtrado_DTO item);
        Task<bool> MIG_Usuarios_AdminDesbloquearYResetear(MIG_Usuarios_AdminDesbloquearYResetear_DTO item);
        Task<bool> MIG_RolOperacion_GuardarPermisos(MIG_RolOperacion_GuardarPermisos_DTO item);
        Task<List<MIG_CatPagina_Listar_Response_DTO>> MIG_CatPagina_Listar(MIG_CatPagina_Listar_DTO item);
        Task<int> MIG_CatPagina_Guardar(MIG_CatPagina_Guardar_DTO item);
        Task<List<object>> MIG_CatRol_Listar();
        Task<int> MIG_CatRol_Crear(MIG_CatRolDTO item);
        Task<bool> MIG_CatRol_Actualizar(MIG_CatRolDTO item);
        Task<int> MIG_CatRol_Clonar(MIG_CatRol_Clonar_DTO item);

        Task<MIG_AvisoPrivacidad_Response_DTO?> MIG_AvisoPrivacidad_ConsultarVigente(int? iCveUnica, int? iCveUsuario = null);
        Task<MIG_AvisoPrivacidad_Response_DTO?> MIG_AvisoPrivacidad_RegistrarFirma(MIG_AvisoPrivacidad_Registrar_DTO item);
        Task<List<MIG_AvisoPrivacidad_Response_DTO>> MIG_AvisoPrivacidad_ConsultarHistorico(int? iCveUnica, int? iCveUsuario = null);
        Task<List<MIG_AvisoPrivacidad_Monitoreo_Response_DTO>> MIG_AvisoPrivacidad_MonitoreoGuarderias(MIG_AvisoPrivacidad_Monitoreo_DTO item);
        Task<List<MIG_AvisoPrivacidad_AdminListarUsuarios_Response_DTO>> MIG_AvisoPrivacidad_AdminListarUsuarios(MIG_AvisoPrivacidad_AdminListarUsuarios_DTO item);

        Task<int> Incidencias_Registrar(MIG_IncidenciaCrear_DTO item);
        Task<IEnumerable<MIG_Incidencia_DTO>> Incidencias_Listar(string estatus, string modulo);
        Task<bool> Incidencias_Actualizar(MIG_IncidenciaActualizar_DTO item);
    }
}
