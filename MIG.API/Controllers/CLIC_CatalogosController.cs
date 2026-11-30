using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using System.Threading.Tasks;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CLIC_CatalogosController : BaseApiController
    {
        private readonly ICLIC_CatalogosService _service;

        public CLIC_CatalogosController(ICLIC_CatalogosService service)
        {
            _service = service;
        }

        [HttpGet("ListarPeriodos")]
        public async Task<IActionResult> ListarPeriodos()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ListarPeriodos(), "CLIC_Catalogos/ListarPeriodos"));
        }

        [HttpGet("ObtenerVersionPorId/{iCveVersion:int}")]
        public async Task<IActionResult> ObtenerVersionPorId(int iCveVersion)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ObtenerVersionPorId(iCveVersion), "CLIC_Catalogos/ObtenerVersionPorId"));
        }
    }
}
