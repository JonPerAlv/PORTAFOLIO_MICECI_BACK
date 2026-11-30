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
    public class NinosController : BaseApiController
    {
        private readonly INinosService _service;

        public NinosController(INinosService service)
        {
            _service = service;
        }

        [HttpPost("NinosUnidades_Registro")]
        public async Task<IActionResult> NinosUnidades_Registro([FromBody] NinosUnidades_Registro_DTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.NinosUnidades_Registro(item), "Ninos/NinosUnidades_Registro"));
        }

        [HttpPost("NinosUnidades_Lista")]
        public async Task<IActionResult> NinosUnidades_Lista([FromBody] NinosUnidadesDTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.NinosUnidades_Lista(item), "Ninos/NinosUnidades_Lista"));
        }
    }
}

