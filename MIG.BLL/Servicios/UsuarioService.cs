using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;

        public UsuarioService(IUsuarioRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Usuarios_CambiarPassword(Usuarios_CambiarPassword_DTO item)
        {
            return await _repo.Usuarios_CambiarPassword(item);
        }

        public async Task<bool> Usuarios_ResetPasswordAdmin(Usuarios_ResetPasswordAdmin_DTO item)
        {
            return await _repo.Usuarios_ResetPasswordAdmin(item);
        }

    }
}
