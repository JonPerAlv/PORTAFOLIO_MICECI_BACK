using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface ICECIP_CatalogosService
    {
        Task<bool> Editar_CECIP_CatDireccionResponsable(CECIP_CatDireccionResponsableDTO item);
        Task<List<CECIP_CatDireccionResponsableDTO>> Leer_CECIP_CatDireccionResponsable();
        Task<List<CECIP_CatDireccionResponsableDTO>> Leer_CECIP_CatDireccionResponsable_Activo();
        Task<bool> Registro_CECIP_CatDireccionResponsable(CECIP_CatDireccionResponsableDTO item);
        Task<bool> Editar_CECIP_CatDonTipoDonante(CECIP_CatDonTipoDonanteDTO item);
        Task<List<CECIP_CatDonTipoDonanteDTO>> Leer_CECIP_CatDonTipoDonante();
        Task<List<CECIP_CatDonTipoDonanteDTO>> Leer_CECIP_CatDonTipoDonante_Activo();
        Task<bool> Registro_CECIP_CatDonTipoDonante(CECIP_CatDonTipoDonanteDTO item);
        Task<bool> Editar_CECIP_CatEstatusObservacion(CECIP_CatEstatusObservacionDTO item);
        Task<List<CECIP_CatEstatusObservacionDTO>> Leer_CECIP_CatEstatusObservacion();
        Task<List<CECIP_CatEstatusObservacionDTO>> Leer_CECIP_CatEstatusObservacion_Activo();
        Task<bool> Registro_CECIP_CatEstatusObservacion(CECIP_CatEstatusObservacionDTO item);
        Task<bool> Editar_CECIP_CatEstatusProyecto(CECIP_CatEstatusProyectoDTO item);
        Task<List<CECIP_CatEstatusProyectoDTO>> Leer_CECIP_CatEstatusProyecto();
        Task<List<CECIP_CatEstatusProyectoDTO>> Leer_CECIP_CatEstatusProyecto_Activo();
        Task<bool> Registro_CECIP_CatEstatusProyecto(CECIP_CatEstatusProyectoDTO item);
        Task<bool> Editar_CECIP_CatEstatusTransicion(CECIP_CatEstatusTransicionDTO item);
        Task<List<CECIP_CatEstatusTransicionDTO>> Leer_CECIP_CatEstatusTransicion();
        Task<List<CECIP_CatEstatusTransicionDTO>> Leer_CECIP_CatEstatusTransicion_Activo();
        Task<bool> Registro_CECIP_CatEstatusTransicion(CECIP_CatEstatusTransicionDTO item);
        Task<bool> Editar_CECIP_CatFase(CECIP_CatFaseDTO item);
        Task<List<CECIP_CatFaseDTO>> Leer_CECIP_CatFase();
        Task<List<CECIP_CatFaseDTO>> Leer_CECIP_CatFase_Activo();
        Task<bool> Registro_CECIP_CatFase(CECIP_CatFaseDTO item);
        Task<bool> Editar_CECIP_CatMeta(CECIP_CatMetaDTO item);
        Task<List<CECIP_CatMetaDTO>> Leer_CECIP_CatMeta();
        Task<List<CECIP_CatMetaDTO>> Leer_CECIP_CatMeta_Activo();
        Task<bool> Registro_CECIP_CatMeta(CECIP_CatMetaDTO item);
        Task<bool> Editar_CECIP_CatMetaAnual(CECIP_CatMetaAnualDTO item);
        Task<List<CECIP_CatMetaAnualDTO>> Leer_CECIP_CatMetaAnual();
        Task<List<CECIP_CatMetaAnualDTO>> Leer_CECIP_CatMetaAnual_Activo();
        Task<bool> Registro_CECIP_CatMetaAnual(CECIP_CatMetaAnualDTO item);
        Task<bool> Editar_CECIP_CatOpcionesRespuesta(CECIP_CatOpcionesRespuestaDTO item);
        Task<List<CECIP_CatOpcionesRespuestaDTO>> Leer_CECIP_CatOpcionesRespuesta();
        Task<List<CECIP_CatOpcionesRespuestaDTO>> Leer_CECIP_CatOpcionesRespuesta_Activo();
        Task<bool> Registro_CECIP_CatOpcionesRespuesta(CECIP_CatOpcionesRespuestaDTO item);
        Task<bool> Editar_CECIP_CatPregunta(CECIP_CatPreguntaDTO item);
        Task<List<CECIP_CatPreguntaDTO>> Leer_CECIP_CatPregunta();
        Task<List<CECIP_CatPreguntaDTO>> Leer_CECIP_CatPregunta_Activo();
        Task<bool> Registro_CECIP_CatPregunta(CECIP_CatPreguntaDTO item);
        Task<bool> Editar_CECIP_CatPrioridad(CECIP_CatPrioridadDTO item);
        Task<List<CECIP_CatPrioridadDTO>> Leer_CECIP_CatPrioridad();
        Task<List<CECIP_CatPrioridadDTO>> Leer_CECIP_CatPrioridad_Activo();
        Task<bool> Registro_CECIP_CatPrioridad(CECIP_CatPrioridadDTO item);
        Task<bool> Editar_CECIP_CatSeccion(CECIP_CatSeccionDTO item);
        Task<List<CECIP_CatSeccionDTO>> Leer_CECIP_CatSeccion();
        Task<List<CECIP_CatSeccionDTO>> Leer_CECIP_CatSeccion_Activo();
        Task<bool> Registro_CECIP_CatSeccion(CECIP_CatSeccionDTO item);
        Task<bool> Editar_CECIP_CatTipoCECI(CECIP_CatTipoCECIDTO item);
        Task<List<CECIP_CatTipoCECIDTO>> Leer_CECIP_CatTipoCECI();
        Task<List<CECIP_CatTipoCECIDTO>> Leer_CECIP_CatTipoCECI_Activo();
        Task<bool> Registro_CECIP_CatTipoCECI(CECIP_CatTipoCECIDTO item);
        Task<bool> Editar_CECIP_CatTipoPropiedad(CECIP_CatTipoPropiedadDTO item);
        Task<List<CECIP_CatTipoPropiedadDTO>> Leer_CECIP_CatTipoPropiedad();
        Task<List<CECIP_CatTipoPropiedadDTO>> Leer_CECIP_CatTipoPropiedad_Activo();
        Task<bool> Registro_CECIP_CatTipoPropiedad(CECIP_CatTipoPropiedadDTO item);
    }
}

