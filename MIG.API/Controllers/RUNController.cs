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
    public class RUNController : BaseApiController
    {
        private readonly IRUNService _service;

        public RUNController(IRUNService service)
        {
            _service = service;
        }

        [HttpPost("RUN_CapacidadUnidad_EliminarTodo")]
        public async Task<IActionResult> RUN_CapacidadUnidad_EliminarTodo([FromBody] RUN_CapacidadUnidad_EliminarTodo_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadUnidad_EliminarTodo(item), "RUN/RUN_CapacidadUnidad_EliminarTodo"));
    }

        [HttpPost("RUN_Capacidad_LeerPorDelegacion")]
        public async Task<IActionResult> RUN_Capacidad_LeerPorDelegacion([FromBody] RUN_Capacidad_LeerPorDelegacion_DTO item)
        {
            if (item != null)
            {
                var del = ResolverAmbitoDelegacion(item.cCveDelegacion);
                if (!string.IsNullOrEmpty(del)) item.cCveDelegacion = del;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_Capacidad_LeerPorDelegacion(item), "RUN/RUN_Capacidad_LeerPorDelegacion"));
        }

        [HttpPost("RUN_PreparaInformacion")]
        public async Task<IActionResult> RUN_PreparaInformacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_PreparaInformacion(), "RUN/RUN_PreparaInformacion"));
    }

        [HttpPost("RUN_CapacidadxSala_Actualizar")]
        public async Task<IActionResult> RUN_CapacidadxSala_Actualizar([FromBody] RUN_CapacidadxSala_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadxSala_Actualizar(item), "RUN/RUN_CapacidadxSala_Actualizar"));
    }

        [HttpPost("RUN_CapacidadSala_Eliminar")]
        public async Task<IActionResult> RUN_CapacidadSala_Eliminar([FromBody] RUN_CapacidadSala_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadSala_Eliminar(item), "RUN/RUN_CapacidadSala_Eliminar"));
    }

        [HttpPost("RUN_CapacidadSala_Crear")]
        public async Task<IActionResult> RUN_CapacidadSala_Crear([FromBody] RUN_CapacidadSala_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadSala_Crear(item), "RUN/RUN_CapacidadSala_Crear"));
    }

        [HttpPost("RUN_Capacidad_LeerPorUnidad")]
        public async Task<IActionResult> RUN_Capacidad_LeerPorUnidad([FromBody] RUN_Capacidad_LeerPorUnidad_DTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_Capacidad_LeerPorUnidad(item), "RUN/RUN_Capacidad_LeerPorUnidad"));
        }

        [HttpPost("RUN_Capacidad_LeerLista")]
        public async Task<IActionResult> RUN_Capacidad_LeerLista()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_Capacidad_LeerLista(), "RUN/RUN_Capacidad_LeerLista"));
    }

        [HttpPost("RUN_CapacidadxSala_Eliminar")]
        public async Task<IActionResult> RUN_CapacidadxSala_Eliminar([FromBody] RUN_CapacidadxSala_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadxSala_Eliminar(item), "RUN/RUN_CapacidadxSala_Eliminar"));
    }

        [HttpPost("RUN_RptListaGuarderiasCercanas")]
        public async Task<IActionResult> RUN_RptListaGuarderiasCercanas([FromBody] RUN_RptListaGuarderiasCercanas_DTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.p_nCveUnica);
                if (idGuarderia.HasValue) item.p_nCveUnica = idGuarderia.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_RptListaGuarderiasCercanas(item), "RUN/RUN_RptListaGuarderiasCercanas"));
        }

        [HttpPost("RUN_CapacidadxSala_Leer")]
        public async Task<IActionResult> RUN_CapacidadxSala_Leer([FromBody] RUN_CapacidadxSala_Leer_DTO item)
        {
            if (item != null)
            {
                var idGuarderia = ResolverAmbitoGuarderia(item.iCveUnica);
                if (idGuarderia.HasValue) item.iCveUnica = idGuarderia.Value;
                var del = ResolverAmbitoDelegacion(item.cCveDelegacion);
                if (!string.IsNullOrEmpty(del)) item.cCveDelegacion = del;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadxSala_Leer(item), "RUN/RUN_CapacidadxSala_Leer"));
        }

        [HttpPost("RUN_CapacidadSala_Leer")]
        public async Task<IActionResult> RUN_CapacidadSala_Leer([FromBody] RUN_CapacidadSala_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadSala_Leer(item), "RUN/RUN_CapacidadSala_Leer"));
    }

        [HttpPost("RUN_RptListaGuarderiasCercanasUbicacionFija")]
        public async Task<IActionResult> RUN_RptListaGuarderiasCercanasUbicacionFija([FromBody] RUN_RptListaGuarderiasCercanasUbicacionFija_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_RptListaGuarderiasCercanasUbicacionFija(item), "RUN/RUN_RptListaGuarderiasCercanasUbicacionFija"));
    }

        [HttpPost("RUN_CapacidadxSala_Crear")]
        public async Task<IActionResult> RUN_CapacidadxSala_Crear([FromBody] RUN_CapacidadxSala_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadxSala_Crear(item), "RUN/RUN_CapacidadxSala_Crear"));
    }

        [HttpPost("RUN_CapacidadSala_Actualizar")]
        public async Task<IActionResult> RUN_CapacidadSala_Actualizar([FromBody] RUN_CapacidadSala_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_CapacidadSala_Actualizar(item), "RUN/RUN_CapacidadSala_Actualizar"));
        }

        [HttpPost("RUN_MigraCapacidad_Cargar")]
        public async Task<IActionResult> RUN_MigraCapacidad_Cargar([FromBody] List<RUN_MigraCapacidadDTO> lista)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.RUN_MigraCapacidad_Cargar(lista), "RUN/RUN_MigraCapacidad_Cargar"));
        }

        [HttpPost("DescargarReporteExcel")]
        public async Task<IActionResult> DescargarReporteExcel([FromBody] ReporteExcelRequestDTO item)
        {
            try
            {
                List<RUN_RptListaReubicarMenores_Response_DTO> dataList;

                if (item.iCveUnica.HasValue && item.iCveUnica.Value > 0)
                {
                    // Guardería seleccionada como punto de referencia
                    var queryDto = new RUN_RptListaReubicarMenores_DTO
                    {
                        iCveUnica = item.iCveUnica.Value,
                        iDistancia = item.iDistancia
                    };
                    dataList = await _service.RUN_RptListaReubicarMenores(queryDto);
                }
                else if (item.nLatitud.HasValue && item.nLongitud.HasValue)
                {
                    // Punto libre / domicilio geocodificado
                    var queryDto = new RUN_RptListaReubicarMenores_LatLon_DTO
                    {
                        nLatitud = item.nLatitud.Value,
                        nLongitud = item.nLongitud.Value,
                        iDistancia = item.iDistancia
                    };
                    dataList = await _service.RUN_RptListaReubicarMenores_LatLon(queryDto);
                }
                else
                {
                    return BadRequest(new MIG.Utility.Response<List<RUN_RptListaReubicarMenores_Response_DTO>> { status = false, msg = "Debe proporcionar una CveUnica o coordenadas (Latitud/Longitud)" });
                }

                var response = new MIG.Utility.Response<List<RUN_RptListaReubicarMenores_Response_DTO>>
                {
                    status = true,
                    msg = "Datos obtenidos correctamente",
                    value = dataList
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new MIG.Utility.Response<List<RUN_RptListaReubicarMenores_Response_DTO>> { status = false, msg = ex.Message });
            }
        }



    }
}

