using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class NinosService : INinosService
    {
        private readonly INinosRepository _repo;

        public NinosService(INinosRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<VW_NinosUnidadesDTO>> NinosUnidades_Lista(NinosUnidadesDTO item)
        {
            return await _repo.NinosUnidades_Lista(item);
        }

        public async Task<bool> NinosUnidades_Registro(NinosUnidades_Registro_DTO item)
        {
            return await _repo.NinosUnidades_Registro(item);
        }

    }
}
