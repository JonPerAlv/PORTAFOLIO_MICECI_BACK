using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface ICVMS_CatalogosService
    {
        Task<bool> Editar_CVMS_CatDocumentos(CVMS_CatDocumentosDTO item);
        Task<List<CVMS_CatDocumentosDTO>> Leer_CVMS_CatDocumentos();
        Task<List<CVMS_CatDocumentosDTO>> Leer_CVMS_CatDocumentos_Activo();
        Task<bool> Registro_CVMS_CatDocumentos(CVMS_CatDocumentosDTO item);
        Task<bool> Editar_CVMS_CatEstatus(CVMS_CatEstatusDTO item);
        Task<List<CVMS_CatEstatusDTO>> Leer_CVMS_CatEstatus();
        Task<List<CVMS_CatEstatusDTO>> Leer_CVMS_CatEstatus_Activo();
        Task<bool> Registro_CVMS_CatEstatus(CVMS_CatEstatusDTO item);
        Task<bool> Editar_CVMS_CatInstalacionGAS(CVMS_CatInstalacionGASDTO item);
        Task<List<CVMS_CatInstalacionGASDTO>> Leer_CVMS_CatInstalacionGAS();
        Task<List<CVMS_CatInstalacionGASDTO>> Leer_CVMS_CatInstalacionGAS_Activo();
        Task<bool> Registro_CVMS_CatInstalacionGAS(CVMS_CatInstalacionGASDTO item);
        Task<bool> Editar_CVMS_CatPregunta(CVMS_CatPreguntaDTO item);
        Task<List<CVMS_CatPreguntaDTO>> Leer_CVMS_CatPregunta();
        Task<List<CVMS_CatPreguntaDTO>> Leer_CVMS_CatPregunta_Activo();
        Task<bool> Registro_CVMS_CatPregunta(CVMS_CatPreguntaDTO item);
        Task<bool> Editar_CVMS_CatPreguntaActivas(CVMS_CatPreguntaActivasDTO item);
        Task<List<CVMS_CatPreguntaActivasDTO>> Leer_CVMS_CatPreguntaActivas();
        Task<List<CVMS_CatPreguntaActivasDTO>> Leer_CVMS_CatPreguntaActivas_Activo();
        Task<bool> Registro_CVMS_CatPreguntaActivas(CVMS_CatPreguntaActivasDTO item);
        Task<bool> Editar_CVMS_CatSeccion(CVMS_CatSeccionDTO item);
        Task<List<CVMS_CatSeccionDTO>> Leer_CVMS_CatSeccion();
        Task<List<CVMS_CatSeccionDTO>> Leer_CVMS_CatSeccion_Activo();
        Task<bool> Registro_CVMS_CatSeccion(CVMS_CatSeccionDTO item);
        Task<bool> Editar_CVMS_CatSubSeccion(CVMS_CatSubSeccionDTO item);
        Task<List<CVMS_CatSubSeccionDTO>> Leer_CVMS_CatSubSeccion();
        Task<List<CVMS_CatSubSeccionDTO>> Leer_CVMS_CatSubSeccion_Activo();
        Task<bool> Registro_CVMS_CatSubSeccion(CVMS_CatSubSeccionDTO item);
        Task<bool> Editar_CVMS_CatTipoDocumento(CVMS_CatTipoDocumentoDTO item);
        Task<List<CVMS_CatTipoDocumentoDTO>> Leer_CVMS_CatTipoDocumento();
        Task<List<CVMS_CatTipoDocumentoDTO>> Leer_CVMS_CatTipoDocumento_Activo();
        Task<bool> Registro_CVMS_CatTipoDocumento(CVMS_CatTipoDocumentoDTO item);
        Task<bool> Editar_CVMS_CatTipoRespuesta(CVMS_CatTipoRespuestaDTO item);
        Task<List<CVMS_CatTipoRespuestaDTO>> Leer_CVMS_CatTipoRespuesta();
        Task<List<CVMS_CatTipoRespuestaDTO>> Leer_CVMS_CatTipoRespuesta_Activo();
        Task<bool> Registro_CVMS_CatTipoRespuesta(CVMS_CatTipoRespuestaDTO item);
        Task<bool> Editar_CVMS_CatTipoRespuestaActivas(CVMS_CatTipoRespuestaActivasDTO item);
        Task<List<CVMS_CatTipoRespuestaActivasDTO>> Leer_CVMS_CatTipoRespuestaActivas();
        Task<List<CVMS_CatTipoRespuestaActivasDTO>> Leer_CVMS_CatTipoRespuestaActivas_Activo();
        Task<bool> Registro_CVMS_CatTipoRespuestaActivas(CVMS_CatTipoRespuestaActivasDTO item);
    }
}

