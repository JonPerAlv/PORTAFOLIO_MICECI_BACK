using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VacunasController : BaseApiController
    {
        private readonly IVACService _service;

        public VacunasController(IVACService service)
        {
            _service = service;
        }

        [HttpPost("sp_VerificarCumplimientoVacunacionCompleto")]
        public async Task<IActionResult> sp_VerificarCumplimientoVacunacionCompleto([FromBody] FiltroCumplimientoDTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => 
                _service.VerificarCumplimientoVacunacionCompleto(item), 
                "Vacunas/sp_VerificarCumplimientoVacunacionCompleto"));
        }

        [HttpPost("sp_VerificarCumplimientoVacunacionCompletoOOAD")]
        public async Task<IActionResult> sp_VerificarCumplimientoVacunacionCompletoOOAD([FromBody] FiltroCumplimientoDTO item)
        {
            if (item != null)
            {
                var del = ResolverAmbitoDelegacion(item.cCveDelegacion);
                if (!string.IsNullOrEmpty(del)) item.cCveDelegacion = del;
            }
            return Ok(await ResponseHelper.WrapAsync(() => 
                _service.VerificarCumplimientoVacunacionCompletoOOAD(item), 
                "Vacunas/sp_VerificarCumplimientoVacunacionCompletoOOAD"));
        }

        [HttpPost("sp_VerificarCumplimientoVacunacionCompletoOOAD_Guard")]
        public async Task<IActionResult> sp_VerificarCumplimientoVacunacionCompletoOOAD_Guard([FromBody] FiltroCumplimientoDTO item)
        {
            if (item != null)
            {
                var del = ResolverAmbitoDelegacion(item.cCveDelegacion);
                if (!string.IsNullOrEmpty(del)) item.cCveDelegacion = del;
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => 
                _service.VerificarCumplimientoVacunacionCompletoOOAD_Guard(item), 
                "Vacunas/sp_VerificarCumplimientoVacunacionCompletoOOAD_Guard"));
        }
    }
}
