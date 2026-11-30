using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface IUsuarioService
    {
        Task<bool> Usuarios_CambiarPassword(Usuarios_CambiarPassword_DTO item);
        Task<bool> Usuarios_ResetPasswordAdmin(Usuarios_ResetPasswordAdmin_DTO item);
    }
}
