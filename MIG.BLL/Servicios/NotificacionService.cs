using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class NotificacionService : INotificacionService
    {
        private readonly INotificacionRepository _repository;

        public NotificacionService(INotificacionRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MIG_NotificacionDTO>> ObtenerActivasPorUsuario(int usuarioId, int rolId)
        {
            return await _repository.ObtenerActivasPorUsuario(usuarioId, rolId);
        }

        public async Task<bool> MarcarLeida(MIG_NotificacionMarcarLeidaDTO dto)
        {
            return await _repository.MarcarLeida(dto.iCveNotificacion, dto.iCveUsuario);
        }

        public async Task<int> Crear(MIG_NotificacionCrearDTO dto)
        {
            return await _repository.Crear(dto);
        }

        public async Task<List<MIG_NotificacionDTO>> ObtenerHistorialAdmin()
        {
            return await _repository.ObtenerHistorialAdmin();
        }

        public async Task<List<MIG_CatRolDTO>> ObtenerRolesActivos()
        {
            return await _repository.ObtenerRolesActivos();
        }

        public async Task<bool> Desactivar(int notificacionId)
        {
            return await _repository.Desactivar(notificacionId);
        }
    }
}
