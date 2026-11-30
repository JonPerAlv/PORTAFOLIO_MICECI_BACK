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
    public class SIREController : BaseApiController
    {
        private readonly ISIREService _service;

        public SIREController(ISIREService service)
        {
            _service = service;
        }

        [HttpPost("SIRE_RegistroFirma_Actualizar")]
        public async Task<IActionResult> SIRE_RegistroFirma_Actualizar([FromBody] SIRE_RegistroFirma_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirma_Actualizar(item), "SIRE/SIRE_RegistroFirma_Actualizar"));
    }

        [HttpPost("SIRE_CorreosNotificacion_Eliminar")]
        public async Task<IActionResult> SIRE_CorreosNotificacion_Eliminar([FromBody] SIRE_CorreosNotificacion_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_CorreosNotificacion_Eliminar(item), "SIRE/SIRE_CorreosNotificacion_Eliminar"));
    }

        [HttpPost("SIRE_RegistroFirmaEliminados_Crear")]
        public async Task<IActionResult> SIRE_RegistroFirmaEliminados_Crear([FromBody] SIRE_RegistroFirmaEliminados_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaEliminados_Crear(item), "SIRE/SIRE_RegistroFirmaEliminados_Crear"));
    }

        [HttpPost("SIRE_RegistroGeneral_Crear")]
        public async Task<IActionResult> SIRE_RegistroGeneral_Crear([FromBody] SIRE_RegistroGeneral_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroGeneral_Crear(item), "SIRE/SIRE_RegistroGeneral_Crear"));
    }

        [HttpPost("SIRE_RegistroEliminado_Eliminar")]
        public async Task<IActionResult> SIRE_RegistroEliminado_Eliminar([FromBody] SIRE_RegistroEliminado_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroEliminado_Eliminar(item), "SIRE/SIRE_RegistroEliminado_Eliminar"));
    }

        [HttpPost("SIRE_RegistroFirmaEliminados_Leer")]
        public async Task<IActionResult> SIRE_RegistroFirmaEliminados_Leer([FromBody] SIRE_RegistroFirmaEliminados_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaEliminados_Leer(item), "SIRE/SIRE_RegistroFirmaEliminados_Leer"));
    }

        [HttpPost("SIRE_RegistroFirma_Eliminar")]
        public async Task<IActionResult> SIRE_RegistroFirma_Eliminar([FromBody] SIRE_RegistroFirma_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirma_Eliminar(item), "SIRE/SIRE_RegistroFirma_Eliminar"));
    }

        [HttpPost("SIRE_Observaciones_Eliminar")]
        public async Task<IActionResult> SIRE_Observaciones_Eliminar([FromBody] SIRE_Observaciones_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Observaciones_Eliminar(item), "SIRE/SIRE_Observaciones_Eliminar"));
    }

        [HttpPost("SIRE_CorreosNotificacion_Crear")]
        public async Task<IActionResult> SIRE_CorreosNotificacion_Crear([FromBody] SIRE_CorreosNotificacion_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_CorreosNotificacion_Crear(item), "SIRE/SIRE_CorreosNotificacion_Crear"));
    }

        [HttpPost("SIRE_sp_GetEstadisticasByDelegacion")]
        public async Task<IActionResult> SIRE_sp_GetEstadisticasByDelegacion([FromBody] SIRE_sp_GetEstadisticasByDelegacion_DTO item)
        {
            if (item != null)
            {
                item.cCveDelegacion = ResolverAmbitoDelegacion(item.cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_sp_GetEstadisticasByDelegacion(item), "SIRE/SIRE_sp_GetEstadisticasByDelegacion"));
        }

        [HttpPost("SIRE_RegistroFirma_Crear")]
        public async Task<IActionResult> SIRE_RegistroFirma_Crear([FromBody] SIRE_RegistroFirma_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirma_Crear(item), "SIRE/SIRE_RegistroFirma_Crear"));
    }

        [HttpPost("SIRE_RegistroFirmaOOAD_Leer")]
        public async Task<IActionResult> SIRE_RegistroFirmaOOAD_Leer([FromBody] SIRE_RegistroFirmaOOAD_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaOOAD_Leer(item), "SIRE/SIRE_RegistroFirmaOOAD_Leer"));
    }

        [HttpPost("SIRE_RegistroFirmaOOAD_Eliminar")]
        public async Task<IActionResult> SIRE_RegistroFirmaOOAD_Eliminar([FromBody] SIRE_RegistroFirmaOOAD_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaOOAD_Eliminar(item), "SIRE/SIRE_RegistroFirmaOOAD_Eliminar"));
    }

        [HttpPost("SIRE_RegistroFirmaOOAD_Crear")]
        public async Task<IActionResult> SIRE_RegistroFirmaOOAD_Crear([FromBody] SIRE_RegistroFirmaOOAD_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaOOAD_Crear(item), "SIRE/SIRE_RegistroFirmaOOAD_Crear"));
    }

        [HttpPost("SIRE_RegistroFirma_Leer")]
        public async Task<IActionResult> SIRE_RegistroFirma_Leer([FromBody] SIRE_RegistroFirma_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirma_Leer(item), "SIRE/SIRE_RegistroFirma_Leer"));
    }

        [HttpPost("SIRE_RegistroEliminado_Crear")]
        public async Task<IActionResult> SIRE_RegistroEliminado_Crear([FromBody] SIRE_RegistroEliminado_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroEliminado_Crear(item), "SIRE/SIRE_RegistroEliminado_Crear"));
    }

        [HttpPost("SIRE_RegistroEliminado_Leer")]
        public async Task<IActionResult> SIRE_RegistroEliminado_Leer([FromBody] SIRE_RegistroEliminado_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroEliminado_Leer(item), "SIRE/SIRE_RegistroEliminado_Leer"));
    }

        [HttpPost("SIRE_RegistroGeneral_Eliminar")]
        public async Task<IActionResult> SIRE_RegistroGeneral_Eliminar([FromBody] SIRE_RegistroGeneral_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroGeneral_Eliminar(item), "SIRE/SIRE_RegistroGeneral_Eliminar"));
    }

        [HttpPost("SIRE_Observaciones_Leer")]
        public async Task<IActionResult> SIRE_Observaciones_Leer([FromBody] SIRE_Observaciones_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Observaciones_Leer(item), "SIRE/SIRE_Observaciones_Leer"));
    }

        [HttpPost("SIRE_CorreosNotificacion_Leer")]
        public async Task<IActionResult> SIRE_CorreosNotificacion_Leer([FromBody] SIRE_CorreosNotificacion_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_CorreosNotificacion_Leer(item), "SIRE/SIRE_CorreosNotificacion_Leer"));
    }

        [HttpPost("SIRE_sp_GetRegistrosCompletosByUnidad")]
        public async Task<IActionResult> SIRE_sp_GetRegistrosCompletosByUnidad([FromBody] SIRE_sp_GetRegistrosCompletosByUnidad_DTO item)
        {
            if (item != null)
            {
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_sp_GetRegistrosCompletosByUnidad(item), "SIRE/SIRE_sp_GetRegistrosCompletosByUnidad"));
        }

        [HttpPost("SIRE_RegistroGeneral_Actualizar")]
        public async Task<IActionResult> SIRE_RegistroGeneral_Actualizar([FromBody] SIRE_RegistroGeneral_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroGeneral_Actualizar(item), "SIRE/SIRE_RegistroGeneral_Actualizar"));
    }

        [HttpPost("SIRE_RegistroGeneral_Leer")]
        public async Task<IActionResult> SIRE_RegistroGeneral_Leer([FromBody] SIRE_RegistroGeneral_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroGeneral_Leer(item), "SIRE/SIRE_RegistroGeneral_Leer"));
    }

        [HttpPost("SIRE_Registro_Eliminar")]
        public async Task<IActionResult> SIRE_Registro_Eliminar([FromBody] SIRE_Registro_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Registro_Eliminar(item), "SIRE/SIRE_Registro_Eliminar"));
    }

        [HttpPost("SIRE_Registro_Actualizar")]
        public async Task<IActionResult> SIRE_Registro_Actualizar([FromBody] SIRE_Registro_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Registro_Actualizar(item), "SIRE/SIRE_Registro_Actualizar"));
    }

        [HttpPost("SIRE_RegistroFirmaOOAD_Actualizar")]
        public async Task<IActionResult> SIRE_RegistroFirmaOOAD_Actualizar([FromBody] SIRE_RegistroFirmaOOAD_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaOOAD_Actualizar(item), "SIRE/SIRE_RegistroFirmaOOAD_Actualizar"));
    }

        [HttpPost("SIRE_Registro_Crear")]
        public async Task<IActionResult> SIRE_Registro_Crear([FromBody] SIRE_Registro_Crear_DTO item)
        {
            if (item != null)
            {
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Registro_Crear(item), "SIRE/SIRE_Registro_Crear"));
        }

        [HttpPost("SIRE_sp_GetRegistroDetalle")]
        public async Task<IActionResult> SIRE_sp_GetRegistroDetalle([FromBody] SIRE_sp_GetRegistroDetalle_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_sp_GetRegistroDetalle(item), "SIRE/SIRE_sp_GetRegistroDetalle"));
    }

        [HttpPost("SIRE_Observaciones_Actualizar")]
        public async Task<IActionResult> SIRE_Observaciones_Actualizar([FromBody] SIRE_Observaciones_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Observaciones_Actualizar(item), "SIRE/SIRE_Observaciones_Actualizar"));
    }

        [HttpPost("SIRE_RegistroFirmaEliminados_Eliminar")]
        public async Task<IActionResult> SIRE_RegistroFirmaEliminados_Eliminar([FromBody] SIRE_RegistroFirmaEliminados_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_RegistroFirmaEliminados_Eliminar(item), "SIRE/SIRE_RegistroFirmaEliminados_Eliminar"));
    }

        [HttpPost("SIRE_Observaciones_Crear")]
        public async Task<IActionResult> SIRE_Observaciones_Crear([FromBody] SIRE_Observaciones_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Observaciones_Crear(item), "SIRE/SIRE_Observaciones_Crear"));
    }

        [HttpPost("SIRE_Registro_Leer")]
        public async Task<IActionResult> SIRE_Registro_Leer([FromBody] SIRE_Registro_Leer_DTO item)
        {
            if (item != null)
            {
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_Registro_Leer(item), "SIRE/SIRE_Registro_Leer"));
        }

        [HttpPost("SIRE_CorreosNotificacion_Actualizar")]
        public async Task<IActionResult> SIRE_CorreosNotificacion_Actualizar([FromBody] SIRE_CorreosNotificacion_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_CorreosNotificacion_Actualizar(item), "SIRE/SIRE_CorreosNotificacion_Actualizar"));
        }

        [HttpPost("SIRE_sp_GetRiesgosSupervision")]
        public async Task<IActionResult> SIRE_sp_GetRiesgosSupervision([FromBody] SIRE_sp_GetRiesgosSupervision_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_sp_GetRiesgosSupervision(item), "SIRE/SIRE_sp_GetRiesgosSupervision"));
        }

        [HttpPost("SIRE_sp_GetRiesgosCercanos")]
        public async Task<IActionResult> SIRE_sp_GetRiesgosCercanos([FromBody] SIRE_sp_GetRiesgosCercanos_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_sp_GetRiesgosCercanos(item), "SIRE/SIRE_sp_GetRiesgosCercanos"));
        }

        [HttpPost("SIRE_GetDashboardCumplimiento")]
        public async Task<IActionResult> SIRE_GetDashboardCumplimiento([FromBody] SIRE_sp_GetEstadisticasByDelegacion_DTO item)
        {
            var del = ResolverAmbitoDelegacion(item?.cCveDelegacion);
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIRE_GetDashboardCumplimiento(del), "SIRE/SIRE_GetDashboardCumplimiento"));
        }
    }
}

