using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios.Contrato
{
    public interface IPersonaService
    {
        Task<bool> PersonalUnidades_Registro(PersonalUnidades_Registro_DTO item);
        Task<bool> Persona_Registro(Persona_Registro_DTO item);
    }
}
