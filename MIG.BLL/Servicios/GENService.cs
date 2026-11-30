using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class GENService : IGENService
    {
        private readonly IGENRepository _repo;

        public GENService(IGENRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> GEN_NinoUnidad_Eliminar(GEN_NinoUnidad_Eliminar_DTO item)
        {
            return await _repo.GEN_NinoUnidad_Eliminar(item);
        }

        public async Task<bool> GEN_NinoUnidad_Crear(GEN_NinoUnidad_Crear_DTO item)
        {
            return await _repo.GEN_NinoUnidad_Crear(item);
        }

        public async Task<bool> GEN_Unidad_Crear(GEN_Unidad_Crear_DTO item)
        {
            return await _repo.GEN_Unidad_Crear(item);
        }

        public async Task<bool> GEN_Persona_Actualizar(GEN_Persona_Actualizar_DTO item)
        {
            return await _repo.GEN_Persona_Actualizar(item);
        }

        public async Task<bool> GEN_Usuario_Verificar2FA(GEN_Usuario_Verificar2FA_DTO item)
        {
            return await _repo.GEN_Usuario_Verificar2FA(item);
        }

        public async Task<bool> GEN_Usuario_ResetPasswordAdmin(GEN_Usuario_ResetPasswordAdmin_DTO item)
        {
            return await _repo.GEN_Usuario_ResetPasswordAdmin(item);
        }

        public async Task<bool> GEN_RolOperacion_Crear(GEN_RolOperacion_Crear_DTO item)
        {
            return await _repo.GEN_RolOperacion_Crear(item);
        }

        public async Task<List<GEN_Unidad_Leer_Response_DTO>> GEN_Unidad_Leer(GEN_Unidad_Leer_DTO item)
        {
            return await _repo.GEN_Unidad_Leer(item);
        }

        public async Task<bool> GEN_UsuarioAcceso_Registrar(GEN_UsuarioAcceso_Registrar_DTO item)
        {
            return await _repo.GEN_UsuarioAcceso_Registrar(item);
        }

        public async Task<List<VW_PersonalUnidadesDTO>> GEN_PersonalUnidad_Leer(GEN_PersonalUnidad_Leer_DTO item)
        {
            return await _repo.GEN_PersonalUnidad_Leer(item);
        }

        public async Task<List<GEN_UnidadDomicilio_Actualizar_Response_DTO>> GEN_UnidadDomicilio_Actualizar(GEN_UnidadDomicilio_Actualizar_DTO item)
        {
            return await _repo.GEN_UnidadDomicilio_Actualizar(item);
        }

        public async Task<List<GEN_Persona_Leer_Response_DTO>> GEN_Persona_LeerPorCURP(GEN_Persona_LeerPorCURP_DTO item)
        {
            return await _repo.GEN_Persona_LeerPorCURP(item);
        }

        public async Task<bool> GEN_Persona_Eliminar(GEN_Persona_Eliminar_DTO item)
        {
            return await _repo.GEN_Persona_Eliminar(item);
        }

        public async Task<List<GEN_Unidad_Actualizar_Response_DTO>> GEN_Unidad_Actualizar(GEN_Unidad_Actualizar_DTO item)
        {
            return await _repo.GEN_Unidad_Actualizar(item);
        }

        public async Task<List<GEN_Usuario_ListarPorDelegacion_Response_DTO>> GEN_Usuario_ListarPorDelegacion(GEN_Usuario_ListarPorDelegacion_DTO item)
        {
            return await _repo.GEN_Usuario_ListarPorDelegacion(item);
        }

        public async Task<List<GEN_PersonalUnidad_Crear_Response_DTO>> GEN_PersonalUnidad_Crear(GEN_PersonalUnidad_Crear_DTO item)
        {
            return await _repo.GEN_PersonalUnidad_Crear(item);
        }

        public async Task<bool> GEN_PersonalUnidad_Eliminar(GEN_PersonalUnidad_Eliminar_DTO item)
        {
            return await _repo.GEN_PersonalUnidad_Eliminar(item);
        }

        public async Task<List<GEN_Persona_Crear_Response_DTO>> GEN_Persona_Crear(GEN_Persona_Crear_DTO item)
        {
            return await _repo.GEN_Persona_Crear(item);
        }

        public async Task<List<VW_NinosUnidadesDTO>> GEN_NinoUnidad_Leer(GEN_NinoUnidad_Leer_DTO item)
        {
            return await _repo.GEN_NinoUnidad_Leer(item);
        }

        public async Task<List<GEN_AuditoriaNombreSP_Response_DTO>> GEN_AuditoriaNombreSP()
        {
            return await _repo.GEN_AuditoriaNombreSP();
        }

        public async Task<bool> GEN_PersonalUnidad_Actualizar(GEN_PersonalUnidad_Actualizar_DTO item)
        {
            return await _repo.GEN_PersonalUnidad_Actualizar(item);
        }

        public async Task<bool> GEN_Usuario_Login(GEN_Usuario_Login_DTO item)
        {
            return await _repo.GEN_Usuario_Login(item);
        }

        public async Task<List<GEN_Persona_Leer_Response_DTO>> GEN_Persona_Leer(GEN_Persona_Leer_DTO item)
        {
            return await _repo.GEN_Persona_Leer(item);
        }

        public async Task<bool> GEN_PasswordMigrar(GEN_PasswordMigrar_DTO item)
        {
            return await _repo.GEN_PasswordMigrar(item);
        }

        public async Task<List<GEN_UnidadDomicilio_Leer_Response_DTO>> GEN_UnidadDomicilio_Leer(GEN_UnidadDomicilio_Leer_DTO item)
        {
            return await _repo.GEN_UnidadDomicilio_Leer(item);
        }

        public async Task<bool> GEN_RolOperacion_Actualizar(GEN_RolOperacion_Actualizar_DTO item)
        {
            return await _repo.GEN_RolOperacion_Actualizar(item);
        }

        public async Task<bool> GEN_AuditoriaLogin(GEN_AuditoriaLogin_DTO item)
        {
            return await _repo.GEN_AuditoriaLogin(item);
        }

        public async Task<List<GEN_Unidad_Eliminar_Response_DTO>> GEN_Unidad_Eliminar(GEN_Unidad_Eliminar_DTO item)
        {
            return await _repo.GEN_Unidad_Eliminar(item);
        }

        public async Task<List<GEN_UnidadDomicilio_Crear_Response_DTO>> GEN_UnidadDomicilio_Crear(GEN_UnidadDomicilio_Crear_DTO item)
        {
            return await _repo.GEN_UnidadDomicilio_Crear(item);
        }

        public async Task<List<GEN_UsuarioGuarderia_Reactivar_Response_DTO>> GEN_UsuarioGuarderia_Reactivar(GEN_UsuarioGuarderia_Reactivar_DTO item)
        {
            return await _repo.GEN_UsuarioGuarderia_Reactivar(item);
        }

        public async Task<List<GEN_Usuario_Leer_Response_DTO>> GEN_Usuario_Leer(GEN_Usuario_Leer_DTO item)
        {
            return await _repo.GEN_Usuario_Leer(item);
        }

        public async Task<bool> GEN_RolOperacion_Eliminar(GEN_RolOperacion_Eliminar_DTO item)
        {
            return await _repo.GEN_RolOperacion_Eliminar(item);
        }

        public async Task<bool> GEN_NinoUnidad_Actualizar(GEN_NinoUnidad_Actualizar_DTO item)
        {
            return await _repo.GEN_NinoUnidad_Actualizar(item);
        }

        public async Task<List<GEN_UnidadDomicilio_Eliminar_Response_DTO>> GEN_UnidadDomicilio_Eliminar(GEN_UnidadDomicilio_Eliminar_DTO item)
        {
            return await _repo.GEN_UnidadDomicilio_Eliminar(item);
        }

        public async Task<bool> GEN_Usuario_CambiarPassword(GEN_Usuario_CambiarPassword_DTO item)
        {
            return await _repo.GEN_Usuario_CambiarPassword(item);
        }

        public async Task<List<CatPuestoDTO>> GEN_CatPuesto_Leer(GEN_CatPuesto_Leer_DTO item)
        {
            return await _repo.GEN_CatPuesto_Leer(item);
        }

        public async Task<int> GEN_CatPuesto_Crear(GEN_CatPuesto_Crear_DTO item)
        {
            return await _repo.GEN_CatPuesto_Crear(item);
        }

        public async Task<bool> GEN_CatPuesto_Actualizar(GEN_CatPuesto_Actualizar_DTO item)
        {
            return await _repo.GEN_CatPuesto_Actualizar(item);
        }
    }
}
