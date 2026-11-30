using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;

namespace MIG.API.Controllers
{
    [Route("api/RAU_Catalogos")]
    [ApiController]
    [Authorize]
    public class RAU_CatalogosController : BaseApiController
    {
        private readonly IRAU_CatalogosService _service;
        public RAU_CatalogosController(IRAU_CatalogosService service) { _service = service; }
        [HttpPut("Editar_RAU_CatActividad")]
        public async Task<IActionResult> Editar_RAU_CatActividad([FromBody] RAU_CatActividadDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatActividad(item), "RAU_Catalogos/Editar_RAU_CatActividad"));
    }
        [HttpGet("Leer_RAU_CatActividad")]
        public async Task<IActionResult> Leer_RAU_CatActividad()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatActividad(), "RAU_Catalogos/Leer_RAU_CatActividad"));
    }
        [HttpGet("Leer_RAU_CatActividad_Activo")]
        public async Task<IActionResult> Leer_RAU_CatActividad_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatActividad_Activo(), "RAU_Catalogos/Leer_RAU_CatActividad_Activo"));
    }
        [HttpPost("Registro_RAU_CatActividad")]
        public async Task<IActionResult> Registro_RAU_CatActividad([FromBody] RAU_CatActividadDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatActividad(item), "RAU_Catalogos/Registro_RAU_CatActividad"));
    }
        [HttpPut("Editar_RAU_CatAgente")]
        public async Task<IActionResult> Editar_RAU_CatAgente([FromBody] RAU_CatAgenteDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatAgente(item), "RAU_Catalogos/Editar_RAU_CatAgente"));
    }
        [HttpGet("Leer_RAU_CatAgente")]
        public async Task<IActionResult> Leer_RAU_CatAgente()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatAgente(), "RAU_Catalogos/Leer_RAU_CatAgente"));
    }
        [HttpGet("Leer_RAU_CatAgente_Activo")]
        public async Task<IActionResult> Leer_RAU_CatAgente_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatAgente_Activo(), "RAU_Catalogos/Leer_RAU_CatAgente_Activo"));
    }
        [HttpPost("Registro_RAU_CatAgente")]
        public async Task<IActionResult> Registro_RAU_CatAgente([FromBody] RAU_CatAgenteDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatAgente(item), "RAU_Catalogos/Registro_RAU_CatAgente"));
    }
        [HttpPut("Editar_RAU_CatAgresor")]
        public async Task<IActionResult> Editar_RAU_CatAgresor([FromBody] RAU_CatAgresorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatAgresor(item), "RAU_Catalogos/Editar_RAU_CatAgresor"));
    }
        [HttpGet("Leer_RAU_CatAgresor")]
        public async Task<IActionResult> Leer_RAU_CatAgresor()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatAgresor(), "RAU_Catalogos/Leer_RAU_CatAgresor"));
    }
        [HttpGet("Leer_RAU_CatAgresor_Activo")]
        public async Task<IActionResult> Leer_RAU_CatAgresor_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatAgresor_Activo(), "RAU_Catalogos/Leer_RAU_CatAgresor_Activo"));
    }
        [HttpPost("Registro_RAU_CatAgresor")]
        public async Task<IActionResult> Registro_RAU_CatAgresor([FromBody] RAU_CatAgresorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatAgresor(item), "RAU_Catalogos/Registro_RAU_CatAgresor"));
    }
        [HttpPut("Editar_RAU_CatCalificaciones")]
        public async Task<IActionResult> Editar_RAU_CatCalificaciones([FromBody] RAU_CatCalificacionesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatCalificaciones(item), "RAU_Catalogos/Editar_RAU_CatCalificaciones"));
    }
        [HttpGet("Leer_RAU_CatCalificaciones")]
        public async Task<IActionResult> Leer_RAU_CatCalificaciones()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatCalificaciones(), "RAU_Catalogos/Leer_RAU_CatCalificaciones"));
    }
        [HttpGet("Leer_RAU_CatCalificaciones_Activo")]
        public async Task<IActionResult> Leer_RAU_CatCalificaciones_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatCalificaciones_Activo(), "RAU_Catalogos/Leer_RAU_CatCalificaciones_Activo"));
    }
        [HttpPost("Registro_RAU_CatCalificaciones")]
        public async Task<IActionResult> Registro_RAU_CatCalificaciones([FromBody] RAU_CatCalificacionesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatCalificaciones(item), "RAU_Catalogos/Registro_RAU_CatCalificaciones"));
    }
        [HttpPut("Editar_RAU_CatCampos")]
        public async Task<IActionResult> Editar_RAU_CatCampos([FromBody] RAU_CatCamposDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatCampos(item), "RAU_Catalogos/Editar_RAU_CatCampos"));
    }
        [HttpGet("Leer_RAU_CatCampos")]
        public async Task<IActionResult> Leer_RAU_CatCampos()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatCampos(), "RAU_Catalogos/Leer_RAU_CatCampos"));
    }
        [HttpGet("Leer_RAU_CatCampos_Activo")]
        public async Task<IActionResult> Leer_RAU_CatCampos_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatCampos_Activo(), "RAU_Catalogos/Leer_RAU_CatCampos_Activo"));
    }
        [HttpPost("Registro_RAU_CatCampos")]
        public async Task<IActionResult> Registro_RAU_CatCampos([FromBody] RAU_CatCamposDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatCampos(item), "RAU_Catalogos/Registro_RAU_CatCampos"));
    }
        [HttpPut("Editar_RAU_CatClasificacion")]
        public async Task<IActionResult> Editar_RAU_CatClasificacion([FromBody] RAU_CatClasificacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatClasificacion(item), "RAU_Catalogos/Editar_RAU_CatClasificacion"));
    }
        [HttpGet("Leer_RAU_CatClasificacion")]
        public async Task<IActionResult> Leer_RAU_CatClasificacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatClasificacion(), "RAU_Catalogos/Leer_RAU_CatClasificacion"));
    }
        [HttpGet("Leer_RAU_CatClasificacion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatClasificacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatClasificacion_Activo(), "RAU_Catalogos/Leer_RAU_CatClasificacion_Activo"));
    }
        [HttpPost("Registro_RAU_CatClasificacion")]
        public async Task<IActionResult> Registro_RAU_CatClasificacion([FromBody] RAU_CatClasificacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatClasificacion(item), "RAU_Catalogos/Registro_RAU_CatClasificacion"));
    }
        [HttpPut("Editar_RAU_CatClasificacionAtencion")]
        public async Task<IActionResult> Editar_RAU_CatClasificacionAtencion([FromBody] RAU_CatClasificacionAtencionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatClasificacionAtencion(item), "RAU_Catalogos/Editar_RAU_CatClasificacionAtencion"));
    }
        [HttpGet("Leer_RAU_CatClasificacionAtencion")]
        public async Task<IActionResult> Leer_RAU_CatClasificacionAtencion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatClasificacionAtencion(), "RAU_Catalogos/Leer_RAU_CatClasificacionAtencion"));
    }
        [HttpGet("Leer_RAU_CatClasificacionAtencion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatClasificacionAtencion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatClasificacionAtencion_Activo(), "RAU_Catalogos/Leer_RAU_CatClasificacionAtencion_Activo"));
    }
        [HttpPost("Registro_RAU_CatClasificacionAtencion")]
        public async Task<IActionResult> Registro_RAU_CatClasificacionAtencion([FromBody] RAU_CatClasificacionAtencionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatClasificacionAtencion(item), "RAU_Catalogos/Registro_RAU_CatClasificacionAtencion"));
    }
        [HttpPut("Editar_RAU_CatComplicacion")]
        public async Task<IActionResult> Editar_RAU_CatComplicacion([FromBody] RAU_CatComplicacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatComplicacion(item), "RAU_Catalogos/Editar_RAU_CatComplicacion"));
    }
        [HttpGet("Leer_RAU_CatComplicacion")]
        public async Task<IActionResult> Leer_RAU_CatComplicacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatComplicacion(), "RAU_Catalogos/Leer_RAU_CatComplicacion"));
    }
        [HttpGet("Leer_RAU_CatComplicacion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatComplicacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatComplicacion_Activo(), "RAU_Catalogos/Leer_RAU_CatComplicacion_Activo"));
    }
        [HttpPost("Registro_RAU_CatComplicacion")]
        public async Task<IActionResult> Registro_RAU_CatComplicacion([FromBody] RAU_CatComplicacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatComplicacion(item), "RAU_Catalogos/Registro_RAU_CatComplicacion"));
    }
        [HttpPut("Editar_RAU_CatConsecuencia")]
        public async Task<IActionResult> Editar_RAU_CatConsecuencia([FromBody] RAU_CatConsecuenciaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatConsecuencia(item), "RAU_Catalogos/Editar_RAU_CatConsecuencia"));
    }
        [HttpGet("Leer_RAU_CatConsecuencia")]
        public async Task<IActionResult> Leer_RAU_CatConsecuencia()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatConsecuencia(), "RAU_Catalogos/Leer_RAU_CatConsecuencia"));
    }
        [HttpGet("Leer_RAU_CatConsecuencia_Activo")]
        public async Task<IActionResult> Leer_RAU_CatConsecuencia_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatConsecuencia_Activo(), "RAU_Catalogos/Leer_RAU_CatConsecuencia_Activo"));
    }
        [HttpPost("Registro_RAU_CatConsecuencia")]
        public async Task<IActionResult> Registro_RAU_CatConsecuencia([FromBody] RAU_CatConsecuenciaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatConsecuencia(item), "RAU_Catalogos/Registro_RAU_CatConsecuencia"));
    }
        [HttpPut("Editar_RAU_CatEstatus")]
        public async Task<IActionResult> Editar_RAU_CatEstatus([FromBody] RAU_CatEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatEstatus(item), "RAU_Catalogos/Editar_RAU_CatEstatus"));
    }
        [HttpGet("Leer_RAU_CatEstatus")]
        public async Task<IActionResult> Leer_RAU_CatEstatus()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatEstatus(), "RAU_Catalogos/Leer_RAU_CatEstatus"));
    }
        [HttpGet("Leer_RAU_CatEstatus_Activo")]
        public async Task<IActionResult> Leer_RAU_CatEstatus_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatEstatus_Activo(), "RAU_Catalogos/Leer_RAU_CatEstatus_Activo"));
    }
        [HttpPost("Registro_RAU_CatEstatus")]
        public async Task<IActionResult> Registro_RAU_CatEstatus([FromBody] RAU_CatEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatEstatus(item), "RAU_Catalogos/Registro_RAU_CatEstatus"));
    }
        [HttpPut("Editar_RAU_CatEstatusObservacion")]
        public async Task<IActionResult> Editar_RAU_CatEstatusObservacion([FromBody] RAU_CatEstatusObservacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatEstatusObservacion(item), "RAU_Catalogos/Editar_RAU_CatEstatusObservacion"));
    }
        [HttpGet("Leer_RAU_CatEstatusObservacion")]
        public async Task<IActionResult> Leer_RAU_CatEstatusObservacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatEstatusObservacion(), "RAU_Catalogos/Leer_RAU_CatEstatusObservacion"));
    }
        [HttpGet("Leer_RAU_CatEstatusObservacion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatEstatusObservacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatEstatusObservacion_Activo(), "RAU_Catalogos/Leer_RAU_CatEstatusObservacion_Activo"));
    }
        [HttpPost("Registro_RAU_CatEstatusObservacion")]
        public async Task<IActionResult> Registro_RAU_CatEstatusObservacion([FromBody] RAU_CatEstatusObservacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatEstatusObservacion(item), "RAU_Catalogos/Registro_RAU_CatEstatusObservacion"));
    }
        [HttpPut("Editar_RAU_CatFormaOcurrio")]
        public async Task<IActionResult> Editar_RAU_CatFormaOcurrio([FromBody] RAU_CatFormaOcurrioDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatFormaOcurrio(item), "RAU_Catalogos/Editar_RAU_CatFormaOcurrio"));
    }
        [HttpGet("Leer_RAU_CatFormaOcurrio")]
        public async Task<IActionResult> Leer_RAU_CatFormaOcurrio()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatFormaOcurrio(), "RAU_Catalogos/Leer_RAU_CatFormaOcurrio"));
    }
        [HttpGet("Leer_RAU_CatFormaOcurrio_Activo")]
        public async Task<IActionResult> Leer_RAU_CatFormaOcurrio_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatFormaOcurrio_Activo(), "RAU_Catalogos/Leer_RAU_CatFormaOcurrio_Activo"));
    }
        [HttpPost("Registro_RAU_CatFormaOcurrio")]
        public async Task<IActionResult> Registro_RAU_CatFormaOcurrio([FromBody] RAU_CatFormaOcurrioDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatFormaOcurrio(item), "RAU_Catalogos/Registro_RAU_CatFormaOcurrio"));
    }
        [HttpPut("Editar_RAU_CatLugarEvento")]
        public async Task<IActionResult> Editar_RAU_CatLugarEvento([FromBody] RAU_CatLugarEventoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatLugarEvento(item), "RAU_Catalogos/Editar_RAU_CatLugarEvento"));
    }
        [HttpGet("Leer_RAU_CatLugarEvento")]
        public async Task<IActionResult> Leer_RAU_CatLugarEvento()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatLugarEvento(), "RAU_Catalogos/Leer_RAU_CatLugarEvento"));
    }
        [HttpGet("Leer_RAU_CatLugarEvento_Activo")]
        public async Task<IActionResult> Leer_RAU_CatLugarEvento_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatLugarEvento_Activo(), "RAU_Catalogos/Leer_RAU_CatLugarEvento_Activo"));
    }
        [HttpPost("Registro_RAU_CatLugarEvento")]
        public async Task<IActionResult> Registro_RAU_CatLugarEvento([FromBody] RAU_CatLugarEventoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatLugarEvento(item), "RAU_Catalogos/Registro_RAU_CatLugarEvento"));
    }
        [HttpPut("Editar_RAU_CatNivelAtencion")]
        public async Task<IActionResult> Editar_RAU_CatNivelAtencion([FromBody] RAU_CatNivelAtencionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatNivelAtencion(item), "RAU_Catalogos/Editar_RAU_CatNivelAtencion"));
    }
        [HttpGet("Leer_RAU_CatNivelAtencion")]
        public async Task<IActionResult> Leer_RAU_CatNivelAtencion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatNivelAtencion(), "RAU_Catalogos/Leer_RAU_CatNivelAtencion"));
    }
        [HttpGet("Leer_RAU_CatNivelAtencion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatNivelAtencion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatNivelAtencion_Activo(), "RAU_Catalogos/Leer_RAU_CatNivelAtencion_Activo"));
    }
        [HttpPost("Registro_RAU_CatNivelAtencion")]
        public async Task<IActionResult> Registro_RAU_CatNivelAtencion([FromBody] RAU_CatNivelAtencionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatNivelAtencion(item), "RAU_Catalogos/Registro_RAU_CatNivelAtencion"));
    }
        [HttpPut("Editar_RAU_CatProfesionalSalud")]
        public async Task<IActionResult> Editar_RAU_CatProfesionalSalud([FromBody] RAU_CatProfesionalSaludDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatProfesionalSalud(item), "RAU_Catalogos/Editar_RAU_CatProfesionalSalud"));
    }
        [HttpGet("Leer_RAU_CatProfesionalSalud")]
        public async Task<IActionResult> Leer_RAU_CatProfesionalSalud()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatProfesionalSalud(), "RAU_Catalogos/Leer_RAU_CatProfesionalSalud"));
    }
        [HttpGet("Leer_RAU_CatProfesionalSalud_Activo")]
        public async Task<IActionResult> Leer_RAU_CatProfesionalSalud_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatProfesionalSalud_Activo(), "RAU_Catalogos/Leer_RAU_CatProfesionalSalud_Activo"));
    }
        [HttpPost("Registro_RAU_CatProfesionalSalud")]
        public async Task<IActionResult> Registro_RAU_CatProfesionalSalud([FromBody] RAU_CatProfesionalSaludDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatProfesionalSalud(item), "RAU_Catalogos/Registro_RAU_CatProfesionalSalud"));
    }
        [HttpPut("Editar_RAU_CatProfesionalSaludIndico")]
        public async Task<IActionResult> Editar_RAU_CatProfesionalSaludIndico([FromBody] RAU_CatProfesionalSaludIndicoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatProfesionalSaludIndico(item), "RAU_Catalogos/Editar_RAU_CatProfesionalSaludIndico"));
    }
        [HttpGet("Leer_RAU_CatProfesionalSaludIndico")]
        public async Task<IActionResult> Leer_RAU_CatProfesionalSaludIndico()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatProfesionalSaludIndico(), "RAU_Catalogos/Leer_RAU_CatProfesionalSaludIndico"));
    }
        [HttpGet("Leer_RAU_CatProfesionalSaludIndico_Activo")]
        public async Task<IActionResult> Leer_RAU_CatProfesionalSaludIndico_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatProfesionalSaludIndico_Activo(), "RAU_Catalogos/Leer_RAU_CatProfesionalSaludIndico_Activo"));
    }
        [HttpPost("Registro_RAU_CatProfesionalSaludIndico")]
        public async Task<IActionResult> Registro_RAU_CatProfesionalSaludIndico([FromBody] RAU_CatProfesionalSaludIndicoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatProfesionalSaludIndico(item), "RAU_Catalogos/Registro_RAU_CatProfesionalSaludIndico"));
    }
        [HttpPut("Editar_RAU_CatSeccion")]
        public async Task<IActionResult> Editar_RAU_CatSeccion([FromBody] RAU_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatSeccion(item), "RAU_Catalogos/Editar_RAU_CatSeccion"));
    }
        [HttpGet("Leer_RAU_CatSeccion")]
        public async Task<IActionResult> Leer_RAU_CatSeccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSeccion(), "RAU_Catalogos/Leer_RAU_CatSeccion"));
    }
        [HttpGet("Leer_RAU_CatSeccion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatSeccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSeccion_Activo(), "RAU_Catalogos/Leer_RAU_CatSeccion_Activo"));
    }
        [HttpPost("Registro_RAU_CatSeccion")]
        public async Task<IActionResult> Registro_RAU_CatSeccion([FromBody] RAU_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatSeccion(item), "RAU_Catalogos/Registro_RAU_CatSeccion"));
    }
        [HttpPut("Editar_RAU_CatSectorSalud")]
        public async Task<IActionResult> Editar_RAU_CatSectorSalud([FromBody] RAU_CatSectorSaludDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatSectorSalud(item), "RAU_Catalogos/Editar_RAU_CatSectorSalud"));
    }
        [HttpGet("Leer_RAU_CatSectorSalud")]
        public async Task<IActionResult> Leer_RAU_CatSectorSalud()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSectorSalud(), "RAU_Catalogos/Leer_RAU_CatSectorSalud"));
    }
        [HttpGet("Leer_RAU_CatSectorSalud_Activo")]
        public async Task<IActionResult> Leer_RAU_CatSectorSalud_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSectorSalud_Activo(), "RAU_Catalogos/Leer_RAU_CatSectorSalud_Activo"));
    }
        [HttpPost("Registro_RAU_CatSectorSalud")]
        public async Task<IActionResult> Registro_RAU_CatSectorSalud([FromBody] RAU_CatSectorSaludDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatSectorSalud(item), "RAU_Catalogos/Registro_RAU_CatSectorSalud"));
    }
        [HttpPut("Editar_RAU_CatSignosSintomas")]
        public async Task<IActionResult> Editar_RAU_CatSignosSintomas([FromBody] RAU_CatSignosSintomasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatSignosSintomas(item), "RAU_Catalogos/Editar_RAU_CatSignosSintomas"));
    }
        [HttpGet("Leer_RAU_CatSignosSintomas")]
        public async Task<IActionResult> Leer_RAU_CatSignosSintomas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSignosSintomas(), "RAU_Catalogos/Leer_RAU_CatSignosSintomas"));
    }
        [HttpGet("Leer_RAU_CatSignosSintomas_Activo")]
        public async Task<IActionResult> Leer_RAU_CatSignosSintomas_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSignosSintomas_Activo(), "RAU_Catalogos/Leer_RAU_CatSignosSintomas_Activo"));
    }
        [HttpPost("Registro_RAU_CatSignosSintomas")]
        public async Task<IActionResult> Registro_RAU_CatSignosSintomas([FromBody] RAU_CatSignosSintomasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatSignosSintomas(item), "RAU_Catalogos/Registro_RAU_CatSignosSintomas"));
    }
        [HttpPut("Editar_RAU_CatSitioAnatomico")]
        public async Task<IActionResult> Editar_RAU_CatSitioAnatomico([FromBody] RAU_CatSitioAnatomicoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatSitioAnatomico(item), "RAU_Catalogos/Editar_RAU_CatSitioAnatomico"));
    }
        [HttpGet("Leer_RAU_CatSitioAnatomico")]
        public async Task<IActionResult> Leer_RAU_CatSitioAnatomico()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSitioAnatomico(), "RAU_Catalogos/Leer_RAU_CatSitioAnatomico"));
    }
        [HttpGet("Leer_RAU_CatSitioAnatomico_Activo")]
        public async Task<IActionResult> Leer_RAU_CatSitioAnatomico_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatSitioAnatomico_Activo(), "RAU_Catalogos/Leer_RAU_CatSitioAnatomico_Activo"));
    }
        [HttpPost("Registro_RAU_CatSitioAnatomico")]
        public async Task<IActionResult> Registro_RAU_CatSitioAnatomico([FromBody] RAU_CatSitioAnatomicoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatSitioAnatomico(item), "RAU_Catalogos/Registro_RAU_CatSitioAnatomico"));
    }
        [HttpPut("Editar_RAU_CatTipoLesion")]
        public async Task<IActionResult> Editar_RAU_CatTipoLesion([FromBody] RAU_CatTipoLesionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatTipoLesion(item), "RAU_Catalogos/Editar_RAU_CatTipoLesion"));
    }
        [HttpGet("Leer_RAU_CatTipoLesion")]
        public async Task<IActionResult> Leer_RAU_CatTipoLesion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatTipoLesion(), "RAU_Catalogos/Leer_RAU_CatTipoLesion"));
    }
        [HttpGet("Leer_RAU_CatTipoLesion_Activo")]
        public async Task<IActionResult> Leer_RAU_CatTipoLesion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatTipoLesion_Activo(), "RAU_Catalogos/Leer_RAU_CatTipoLesion_Activo"));
    }
        [HttpPost("Registro_RAU_CatTipoLesion")]
        public async Task<IActionResult> Registro_RAU_CatTipoLesion([FromBody] RAU_CatTipoLesionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatTipoLesion(item), "RAU_Catalogos/Registro_RAU_CatTipoLesion"));
    }
        [HttpPut("Editar_RAU_CatTipoObservador")]
        public async Task<IActionResult> Editar_RAU_CatTipoObservador([FromBody] RAU_CatTipoObservadorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatTipoObservador(item), "RAU_Catalogos/Editar_RAU_CatTipoObservador"));
    }
        [HttpGet("Leer_RAU_CatTipoObservador")]
        public async Task<IActionResult> Leer_RAU_CatTipoObservador()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatTipoObservador(), "RAU_Catalogos/Leer_RAU_CatTipoObservador"));
    }
        [HttpGet("Leer_RAU_CatTipoObservador_Activo")]
        public async Task<IActionResult> Leer_RAU_CatTipoObservador_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatTipoObservador_Activo(), "RAU_Catalogos/Leer_RAU_CatTipoObservador_Activo"));
    }
        [HttpPost("Registro_RAU_CatTipoObservador")]
        public async Task<IActionResult> Registro_RAU_CatTipoObservador([FromBody] RAU_CatTipoObservadorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatTipoObservador(item), "RAU_Catalogos/Registro_RAU_CatTipoObservador"));
    }
    
        [HttpGet("Leer_RAU_CatDiagnosticoUnificado")]
        public async Task<IActionResult> Leer_RAU_CatDiagnosticoUnificado()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatDiagnosticoUnificado(), "RAU_Catalogos/Leer_RAU_CatDiagnosticoUnificado"));
        }

        [HttpGet("Leer_RAU_CatDiagnosticoUnificado_Activo")]
        public async Task<IActionResult> Leer_RAU_CatDiagnosticoUnificado_Activo()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_RAU_CatDiagnosticoUnificado_Activo(), "RAU_Catalogos/Leer_RAU_CatDiagnosticoUnificado_Activo"));
        }

        [HttpPost("Registro_RAU_CatDiagnosticoUnificado")]
        public async Task<IActionResult> Registro_RAU_CatDiagnosticoUnificado([FromBody] RAU_CatDiagnosticoUnificadoDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_RAU_CatDiagnosticoUnificado(item), "RAU_Catalogos/Registro_RAU_CatDiagnosticoUnificado"));
        }

        [HttpPut("Editar_RAU_CatDiagnosticoUnificado")]
        public async Task<IActionResult> Editar_RAU_CatDiagnosticoUnificado([FromBody] RAU_CatDiagnosticoUnificadoDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_RAU_CatDiagnosticoUnificado(item), "RAU_Catalogos/Editar_RAU_CatDiagnosticoUnificado"));
        }
}
}


