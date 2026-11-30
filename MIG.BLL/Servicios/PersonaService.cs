using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class PersonaService : IPersonaService
    {
        private readonly IPersonaRepository _repo;

        public PersonaService(IPersonaRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> PersonalUnidades_Registro(PersonalUnidades_Registro_DTO item)
        {
            return await _repo.PersonalUnidades_Registro(item);
        }

        public async Task<bool> Persona_Registro(Persona_Registro_DTO item)
        {
            return await _repo.Persona_Registro(item);
        }

    }
}
