using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface IMPS_CatalogosService
    {
        Task<bool> Editar_MPS_CatEstatusVisita(MPS_CatEstatusVisitaDTO item);
        Task<List<MPS_CatEstatusVisitaDTO>> Leer_MPS_CatEstatusVisita();
        Task<List<MPS_CatEstatusVisitaDTO>> Leer_MPS_CatEstatusVisita_Activo();
        Task<bool> Registro_MPS_CatEstatusVisita(MPS_CatEstatusVisitaDTO item);
        Task<bool> Editar_MPS_CatPregunta(MPS_CatPreguntaDTO item);
        Task<List<MPS_CatPreguntaDTO>> Leer_MPS_CatPregunta();
        Task<List<MPS_CatPreguntaDTO>> Leer_MPS_CatPregunta_Activo();
        Task<bool> Registro_MPS_CatPregunta(MPS_CatPreguntaDTO item);
        Task<bool> Editar_MPS_CatPreguntaActivas(MPS_CatPreguntaActivasDTO item);
        Task<List<MPS_CatPreguntaActivasDTO>> Leer_MPS_CatPreguntaActivas();
        Task<List<MPS_CatPreguntaActivasDTO>> Leer_MPS_CatPreguntaActivas_Activo();
        Task<bool> Registro_MPS_CatPreguntaActivas(MPS_CatPreguntaActivasDTO item);
        Task<bool> Editar_MPS_CatSeccion(MPS_CatSeccionDTO item);
        Task<List<MPS_CatSeccionDTO>> Leer_MPS_CatSeccion();
        Task<List<MPS_CatSeccionDTO>> Leer_MPS_CatSeccion_Activo();
        Task<bool> Registro_MPS_CatSeccion(MPS_CatSeccionDTO item);
        Task<bool> Editar_MPS_CatTipoRespuesta(MPS_CatTipoRespuestaDTO item);
        Task<List<MPS_CatTipoRespuestaDTO>> Leer_MPS_CatTipoRespuesta();
        Task<List<MPS_CatTipoRespuestaDTO>> Leer_MPS_CatTipoRespuesta_Activo();
        Task<bool> Registro_MPS_CatTipoRespuesta(MPS_CatTipoRespuestaDTO item);
        Task<bool> Editar_MPS_CatTipoRespuestaActivas(MPS_CatTipoRespuestaActivasDTO item);
        Task<List<MPS_CatTipoRespuestaActivasDTO>> Leer_MPS_CatTipoRespuestaActivas();
        Task<List<MPS_CatTipoRespuestaActivasDTO>> Leer_MPS_CatTipoRespuestaActivas_Activo();
        Task<bool> Registro_MPS_CatTipoRespuestaActivas(MPS_CatTipoRespuestaActivasDTO item);
    }
}

