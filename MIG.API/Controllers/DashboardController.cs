using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
namespace MIG.API.Controllers;
[ApiController]
    [Authorize]
[Route("api/[controller]")]
public sealed class DashboardController(IDashboardService service) : BaseApiController
{
    [HttpPost("BR")]
    public async Task<IActionResult> BR([FromBody] DashboardFiltroDTO filtro) =>
        Ok(await ResponseHelper.WrapAsync(() => service.BR(filtro), "Dashboard/BR"));
    [HttpPost("SIMS")]
    public async Task<IActionResult> SIMS([FromBody] DashboardFiltroDTO filtro) =>
        Ok(await ResponseHelper.WrapAsync(() => service.SIMS(filtro), "Dashboard/SIMS"));
    [HttpPost("SIRE")]
    public async Task<IActionResult> SIRE([FromBody] DashboardFiltroDTO filtro) =>
        Ok(await ResponseHelper.WrapAsync(() => service.SIRE(filtro), "Dashboard/SIRE"));
    [HttpPost("VAC")]
    public async Task<IActionResult> VAC([FromBody] DashboardFiltroDTO filtro) =>
        Ok(await ResponseHelper.WrapAsync(() => service.VAC(filtro), "Dashboard/VAC"));
}
