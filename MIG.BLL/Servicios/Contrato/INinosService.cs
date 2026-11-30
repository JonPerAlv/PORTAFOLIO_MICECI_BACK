using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface INinosService
    {
        Task<List<VW_NinosUnidadesDTO>> NinosUnidades_Lista(NinosUnidadesDTO item);
        Task<bool> NinosUnidades_Registro(NinosUnidades_Registro_DTO item);
    }
}
