using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Collections.Generic;

using MIG.API.Helpers;
using System.Threading.Tasks;


using MIG.API.Helpers;
namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PersonaController : BaseApiController
    {
        private readonly IPersonaService _service;

        public PersonaController(IPersonaService service)
        {
            _service = service;
        }

        [HttpPost("PersonalUnidades_Registro")]
        public async Task<IActionResult> PersonalUnidades_Registro([FromBody] PersonalUnidades_Registro_DTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.PersonalUnidades_Registro(item), "Persona/PersonalUnidades_Registro"));
        }

        [HttpPost("Persona_Registro")]
        public async Task<IActionResult> Persona_Registro([FromBody] Persona_Registro_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Persona_Registro(item), "Persona/Persona_Registro"));
    }

    }
}

