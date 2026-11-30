using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface INotificacionRepository
    {
        Task<List<MIG_NotificacionDTO>> ObtenerActivasPorUsuario(int usuarioId, int rolId);
        Task<bool> MarcarLeida(int notificacionId, int usuarioId);
        Task<int> Crear(MIG_NotificacionCrearDTO dto);
        Task<List<MIG_NotificacionDTO>> ObtenerHistorialAdmin();
        Task<List<MIG_CatRolDTO>> ObtenerRolesActivos();
        Task<bool> Desactivar(int notificacionId);
    }
}
