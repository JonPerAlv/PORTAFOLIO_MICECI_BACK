using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.API.Helpers;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CECIPController : BaseApiController
    {
        private readonly ICECIPService _service;

        public CECIPController(ICECIPService service)
        {
            _service = service;
        }

        [HttpPost("CECIP_Observacion_Eliminar")]
        public async Task<IActionResult> CECIP_Observacion_Eliminar([FromBody] CECIP_Observacion_Eliminar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Observacion_Eliminar(item), "CECIP/CECIP_Observacion_Eliminar"));
        }

        [HttpPost("CECIP_EstatusHistorial_Crear")]
        public async Task<IActionResult> CECIP_EstatusHistorial_Crear([FromBody] CECIP_EstatusHistorial_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_EstatusHistorial_Crear(item), "CECIP/CECIP_EstatusHistorial_Crear"));
        }

        [HttpPost("CECIP_Fase_Editar")]
        public async Task<IActionResult> CECIP_Fase_Editar([FromBody] CECIP_Fase_Editar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Fase_Editar(item), "CECIP/CECIP_Fase_Editar"));
        }

        [HttpPost("CECIP_ProyectoAvance_LeerResumen")]
        public async Task<IActionResult> CECIP_ProyectoAvance_LeerResumen([FromBody] CECIP_ProyectoAvance_LeerResumen_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoAvance_LeerResumen(item), "CECIP/CECIP_ProyectoAvance_LeerResumen"));
        }

        [HttpPost("CECIP_INEGI_Localidad_Leer")]
        public async Task<IActionResult> CECIP_INEGI_Localidad_Leer([FromBody] CECIP_INEGI_Localidad_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_INEGI_Localidad_Leer(item), "CECIP/CECIP_INEGI_Localidad_Leer"));
        }

        [HttpPost("CECIP_PreguntaTipoDonante_Leer")]
        public async Task<IActionResult> CECIP_PreguntaTipoDonante_Leer([FromBody] CECIP_PreguntaTipoDonante_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_PreguntaTipoDonante_Leer(item), "CECIP/CECIP_PreguntaTipoDonante_Leer"));
        }

        [HttpPost("CECIP_SeguimientoMetasConsolidado_2")]
        public async Task<IActionResult> CECIP_SeguimientoMetasConsolidado_2([FromBody] CECIP_SeguimientoMetasConsolidado_2_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_SeguimientoMetasConsolidado_2(item), "CECIP/CECIP_SeguimientoMetasConsolidado_2"));
        }

        [HttpPost("CECIP_Avance_Leer")]
        public async Task<IActionResult> CECIP_Avance_Leer([FromBody] CECIP_Avance_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Avance_Leer(item), "CECIP/CECIP_Avance_Leer"));
        }

        [HttpPost("CECIP_EstatusHistorial_Leer")]
        public async Task<IActionResult> CECIP_EstatusHistorial_Leer([FromBody] CECIP_EstatusHistorial_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_EstatusHistorial_Leer(item), "CECIP/CECIP_EstatusHistorial_Leer"));
        }

        [HttpPost("CECIP_Observacion_Editar")]
        public async Task<IActionResult> CECIP_Observacion_Editar([FromBody] CECIP_Observacion_Editar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Observacion_Editar(item), "CECIP/CECIP_Observacion_Editar"));
        }

        [HttpPost("CECIP_Dashboard_Leer")]
        public async Task<IActionResult> CECIP_Dashboard_Leer()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Dashboard_Leer(), "CECIP/CECIP_Dashboard_Leer"));
        }

        [HttpPost("CECIP_MetaSeguimiento_LeerConsolidado")]
        public async Task<IActionResult> CECIP_MetaSeguimiento_LeerConsolidado([FromBody] CECIP_MetaSeguimiento_LeerConsolidado_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_MetaSeguimiento_LeerConsolidado(item), "CECIP/CECIP_MetaSeguimiento_LeerConsolidado"));
        }

        [HttpPost("CECIP_ProyectoRespuesta_Leer")]
        public async Task<IActionResult> CECIP_ProyectoRespuesta_Leer([FromBody] CECIP_ProyectoRespuesta_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoRespuesta_Leer(item), "CECIP/CECIP_ProyectoRespuesta_Leer"));
        }

        [HttpPost("CECIP_ProyectoEstatus_ValidarMasivo")]
        public async Task<IActionResult> CECIP_ProyectoEstatus_ValidarMasivo()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoEstatus_ValidarMasivo(), "CECIP/CECIP_ProyectoEstatus_ValidarMasivo"));
        }

        [HttpPost("CECIP_Fase_Eliminar")]
        public async Task<IActionResult> CECIP_Fase_Eliminar([FromBody] CECIP_Fase_Eliminar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Fase_Eliminar(item), "CECIP/CECIP_Fase_Eliminar"));
        }

        [HttpPost("CECIP_Pregunta_Auditoria")]
        public async Task<IActionResult> CECIP_Pregunta_Auditoria()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Pregunta_Auditoria(), "CECIP/CECIP_Pregunta_Auditoria"));
        }

        [HttpPost("CECIP_Modelo_Leer")]
        public async Task<IActionResult> CECIP_Modelo_Leer([FromBody] CECIP_Modelo_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Modelo_Leer(item), "CECIP/CECIP_Modelo_Leer"));
        }

        [HttpPost("CECIP_Imagen_Eliminar")]
        public async Task<IActionResult> CECIP_Imagen_Eliminar([FromBody] CECIP_Imagen_Eliminar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Imagen_Eliminar(item), "CECIP/CECIP_Imagen_Eliminar"));
        }

        [HttpPost("CECIP_Descarte_LeerPorProyecto")]
        public async Task<IActionResult> CECIP_Descarte_LeerPorProyecto([FromBody] CECIP_Descarte_LeerPorProyecto_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Descarte_LeerPorProyecto(item), "CECIP/CECIP_Descarte_LeerPorProyecto"));
        }

        [HttpPost("CECIP_Proyecto_Actualizar")]
        public async Task<IActionResult> CECIP_Proyecto_Actualizar([FromBody] CECIP_Proyecto_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Proyecto_Actualizar(item), "CECIP/CECIP_Proyecto_Actualizar"));
        }

        [HttpPost("CECIP_Imagen_Leer")]
        public async Task<IActionResult> CECIP_Imagen_Leer([FromBody] CECIP_Imagen_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Imagen_Leer(item), "CECIP/CECIP_Imagen_Leer"));
        }

        [HttpPost("CECIP_Reporte_LeerRespuestas")]
        public async Task<IActionResult> CECIP_Reporte_LeerRespuestas([FromBody] CECIP_Reporte_LeerRespuestas_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Reporte_LeerRespuestas(item), "CECIP/CECIP_Reporte_LeerRespuestas"));
        }

        [HttpPost("CECIP_Meta_UpsertPorEntidad")]
        public async Task<IActionResult> CECIP_Meta_UpsertPorEntidad([FromBody] CECIP_Meta_UpsertPorEntidad_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Meta_UpsertPorEntidad(item), "CECIP/CECIP_Meta_UpsertPorEntidad"));
        }

        [HttpPost("CECIP_PreguntaReserva_LeerPorSeccion3")]
        public async Task<IActionResult> CECIP_PreguntaReserva_LeerPorSeccion3()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_PreguntaReserva_LeerPorSeccion3(), "CECIP/CECIP_PreguntaReserva_LeerPorSeccion3"));
        }

        [HttpPost("CECIP_Imagen_Reactivar")]
        public async Task<IActionResult> CECIP_Imagen_Reactivar([FromBody] CECIP_Imagen_Reactivar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Imagen_Reactivar(item), "CECIP/CECIP_Imagen_Reactivar"));
        }

        [HttpPost("CECIP_Reporte_LeerAvance")]
        public async Task<IActionResult> CECIP_Reporte_LeerAvance([FromBody] CECIP_Reporte_LeerAvance_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Reporte_LeerAvance(item), "CECIP/CECIP_Reporte_LeerAvance"));
        }

        [HttpPost("CECIP_AvanceSeccion_Leer")]
        public async Task<IActionResult> CECIP_AvanceSeccion_Leer([FromBody] CECIP_AvanceSeccion_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_AvanceSeccion_Leer(item), "CECIP/CECIP_AvanceSeccion_Leer"));
        }

        [HttpPost("CECIP_ProyectoSeccionAvance_Leer")]
        public async Task<IActionResult> CECIP_ProyectoSeccionAvance_Leer([FromBody] CECIP_ProyectoSeccionAvance_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoSeccionAvance_Leer(item), "CECIP/CECIP_ProyectoSeccionAvance_Leer"));
        }

        [HttpPost("CECIP_ProyectoSeccionAvance_Actualizar")]
        public async Task<IActionResult> CECIP_ProyectoSeccionAvance_Actualizar([FromBody] CECIP_ProyectoSeccionAvance_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoSeccionAvance_Actualizar(item), "CECIP/CECIP_ProyectoSeccionAvance_Actualizar"));
        }

        [HttpPost("CECIP_Proyecto_Eliminar")]
        public async Task<IActionResult> CECIP_Proyecto_Eliminar([FromBody] CECIP_Proyecto_Eliminar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Proyecto_Eliminar(item), "CECIP/CECIP_Proyecto_Eliminar"));
        }

        [HttpPost("CECIP_Fase_Crear")]
        public async Task<IActionResult> CECIP_Fase_Crear([FromBody] CECIP_Fase_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Fase_Crear(item), "CECIP/CECIP_Fase_Crear"));
        }

        [HttpPost("CECIP_INEGI_EntidadFederativa_Leer")]
        public async Task<IActionResult> CECIP_INEGI_EntidadFederativa_Leer()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_INEGI_EntidadFederativa_Leer(), "CECIP/CECIP_INEGI_EntidadFederativa_Leer"));
        }

        [HttpPost("CECIP_Reactivo_Leer")]
        public async Task<IActionResult> CECIP_Reactivo_Leer([FromBody] CECIP_Reactivo_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Reactivo_Leer(item), "CECIP/CECIP_Reactivo_Leer"));
        }

        [HttpPost("CECIP_Estatus_CalcularDinamico")]
        public async Task<IActionResult> CECIP_Estatus_CalcularDinamico([FromBody] CECIP_Estatus_CalcularDinamico_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Estatus_CalcularDinamico(item), "CECIP/CECIP_Estatus_CalcularDinamico"));
        }

        [HttpPost("CECIP_Fase_Leer")]
        public async Task<IActionResult> CECIP_Fase_Leer([FromBody] CECIP_Fase_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Fase_Leer(item), "CECIP/CECIP_Fase_Leer"));
        }

        [HttpPost("CECIP_Meta_Leer")]
        public async Task<IActionResult> CECIP_Meta_Leer()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Meta_Leer(), "CECIP/CECIP_Meta_Leer"));
        }

        [HttpPost("CECIP_ProyectoFase_Leer")]
        public async Task<IActionResult> CECIP_ProyectoFase_Leer([FromBody] CECIP_ProyectoFase_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoFase_Leer(item), "CECIP/CECIP_ProyectoFase_Leer"));
        }

        [HttpPost("CECIP_Proyecto_Crear")]
        public async Task<IActionResult> CECIP_Proyecto_Crear([FromBody] CECIP_Proyecto_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Proyecto_Crear(item), "CECIP/CECIP_Proyecto_Crear"));
        }

        [HttpPost("CECIP_Respuesta_Leer")]
        public async Task<IActionResult> CECIP_Respuesta_Leer([FromBody] CECIP_Respuesta_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Respuesta_Leer(item), "CECIP/CECIP_Respuesta_Leer"));
        }

        [HttpPost("CECIP_Observacion_Leer")]
        public async Task<IActionResult> CECIP_Observacion_Leer([FromBody] CECIP_Observacion_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Observacion_Leer(item), "CECIP/CECIP_Observacion_Leer"));
        }

        [HttpPost("CECIP_Reporte_LeerCompleto")]
        public async Task<IActionResult> CECIP_Reporte_LeerCompleto([FromBody] CECIP_Reporte_LeerCompleto_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Reporte_LeerCompleto(item), "CECIP/CECIP_Reporte_LeerCompleto"));
        }

        [HttpPost("CECIP_Imagen_Crear")]
        public async Task<IActionResult> CECIP_Imagen_Crear([FromBody] CECIP_Imagen_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Imagen_Crear(item), "CECIP/CECIP_Imagen_Crear"));
        }

        [HttpPost("CECIP_Proyecto_LeerParaMapa")]
        public async Task<IActionResult> CECIP_Proyecto_LeerParaMapa([FromBody] CECIP_Proyecto_LeerParaMapa_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Proyecto_LeerParaMapa(item), "CECIP/CECIP_Proyecto_LeerParaMapa"));
        }

        [HttpPost("CECIP_INEGI_Municipio_Leer")]
        public async Task<IActionResult> CECIP_INEGI_Municipio_Leer([FromBody] CECIP_INEGI_Municipio_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_INEGI_Municipio_Leer(item), "CECIP/CECIP_INEGI_Municipio_Leer"));
        }

        [HttpPost("CECIP_ProyectoRespuesta_Actualizar")]
        public async Task<IActionResult> CECIP_ProyectoRespuesta_Actualizar([FromBody] CECIP_ProyectoRespuesta_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_ProyectoRespuesta_Actualizar(item), "CECIP/CECIP_ProyectoRespuesta_Actualizar"));
        }

        [HttpPost("CECIP_Descarte_Insertar")]
        public async Task<IActionResult> CECIP_Descarte_Insertar([FromBody] CECIP_Descarte_Insertar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Descarte_Insertar(item), "CECIP/CECIP_Descarte_Insertar"));
        }

        [HttpPost("CECIP_PreguntaDonante_LeerPorSeccion3")]
        public async Task<IActionResult> CECIP_PreguntaDonante_LeerPorSeccion3()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_PreguntaDonante_LeerPorSeccion3(), "CECIP/CECIP_PreguntaDonante_LeerPorSeccion3"));
        }

        [HttpPost("CECIP_Proyecto_Leer")]
        public async Task<IActionResult> CECIP_Proyecto_Leer([FromBody] CECIP_Proyecto_Leer_DTO item)
        {
            if (item != null)
            {
                item.cCveDelegacion = ResolverAmbitoDelegacion(item.cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Proyecto_Leer(item), "CECIP/CECIP_Proyecto_Leer"));
        }

        [HttpPost("CECIP_EstatusFaseRel_Leer")]
        public async Task<IActionResult> CECIP_EstatusFaseRel_Leer([FromBody] CECIP_EstatusFaseRel_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_EstatusFaseRel_Leer(item), "CECIP/CECIP_EstatusFaseRel_Leer"));
        }

        [HttpPost("CECIP_Observacion_Crear")]
        public async Task<IActionResult> CECIP_Observacion_Crear([FromBody] CECIP_Observacion_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CECIP_Observacion_Crear(item), "CECIP/CECIP_Observacion_Crear"));
        }

    }
}
