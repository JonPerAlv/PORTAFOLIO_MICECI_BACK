using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IPersonaRepository
    {
        Task<bool> PersonalUnidades_Registro(PersonalUnidades_Registro_DTO item);
        Task<bool> Persona_Registro(Persona_Registro_DTO item);
    }
}
