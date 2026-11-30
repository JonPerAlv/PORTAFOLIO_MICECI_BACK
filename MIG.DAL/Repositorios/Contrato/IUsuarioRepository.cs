using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IUsuarioRepository
    {
        Task<bool> Usuarios_CambiarPassword(Usuarios_CambiarPassword_DTO item);
        Task<bool> Usuarios_ResetPasswordAdmin(Usuarios_ResetPasswordAdmin_DTO item);
    }
}
