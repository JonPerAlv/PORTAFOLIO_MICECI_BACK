using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface IVAC_CatalogosService
    {
        Task<bool> Editar_VAC_CatEnfermedades(VAC_CatEnfermedadesDTO item);
        Task<List<VAC_CatEnfermedadesDTO>> Leer_VAC_CatEnfermedades();
        Task<List<VAC_CatEnfermedadesDTO>> Leer_VAC_CatEnfermedades_Activo();
        Task<bool> Registro_VAC_CatEnfermedades(VAC_CatEnfermedadesDTO item);
        Task<bool> Editar_VAC_CatMotivosJustificaciones(VAC_CatMotivosJustificacionesDTO item);
        Task<List<VAC_CatMotivosJustificacionesDTO>> Leer_VAC_CatMotivosJustificaciones();
        Task<List<VAC_CatMotivosJustificacionesDTO>> Leer_VAC_CatMotivosJustificaciones_Activo();
        Task<bool> Registro_VAC_CatMotivosJustificaciones(VAC_CatMotivosJustificacionesDTO item);
        Task<bool> Editar_VAC_CatPeriodoInvernal(VAC_CatPeriodoInvernalDTO item);
        Task<List<VAC_CatPeriodoInvernalDTO>> Leer_VAC_CatPeriodoInvernal();
        Task<List<VAC_CatPeriodoInvernalDTO>> Leer_VAC_CatPeriodoInvernal_Activo();
        Task<bool> Registro_VAC_CatPeriodoInvernal(VAC_CatPeriodoInvernalDTO item);
        Task<bool> Editar_VAC_CatReactivo(VAC_CatReactivoDTO item);
        Task<List<VAC_CatReactivoDTO>> Leer_VAC_CatReactivo();
        Task<List<VAC_CatReactivoDTO>> Leer_VAC_CatReactivo_Activo();
        Task<bool> Registro_VAC_CatReactivo(VAC_CatReactivoDTO item);
    }
}

