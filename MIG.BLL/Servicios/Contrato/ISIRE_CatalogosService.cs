using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface ISIRE_CatalogosService
    {
        Task<bool> Editar_SIRE_CatEstatusFirma(SIRE_CatEstatusFirmaDTO item);
        Task<List<SIRE_CatEstatusFirmaDTO>> Leer_SIRE_CatEstatusFirma();
        Task<List<SIRE_CatEstatusFirmaDTO>> Leer_SIRE_CatEstatusFirma_Activo();
        Task<bool> Registro_SIRE_CatEstatusFirma(SIRE_CatEstatusFirmaDTO item);
        Task<bool> Editar_SIRE_CatEstatusGeneral(SIRE_CatEstatusGeneralDTO item);
        Task<List<SIRE_CatEstatusGeneralDTO>> Leer_SIRE_CatEstatusGeneral();
        Task<List<SIRE_CatEstatusGeneralDTO>> Leer_SIRE_CatEstatusGeneral_Activo();
        Task<bool> Registro_SIRE_CatEstatusGeneral(SIRE_CatEstatusGeneralDTO item);
        Task<bool> Editar_SIRE_CatEstatusRegistro(SIRE_CatEstatusRegistroDTO item);
        Task<List<SIRE_CatEstatusRegistroDTO>> Leer_SIRE_CatEstatusRegistro();
        Task<List<SIRE_CatEstatusRegistroDTO>> Leer_SIRE_CatEstatusRegistro_Activo();
        Task<bool> Registro_SIRE_CatEstatusRegistro(SIRE_CatEstatusRegistroDTO item);
        Task<bool> Editar_SIRE_CatPeriodosProgramacion(SIRE_CatPeriodosProgramacionDTO item);
        Task<List<SIRE_CatPeriodosProgramacionDTO>> Leer_SIRE_CatPeriodosProgramacion();
        Task<List<SIRE_CatPeriodosProgramacionDTO>> Leer_SIRE_CatPeriodosProgramacion_Activo();
        Task<bool> Registro_SIRE_CatPeriodosProgramacion(SIRE_CatPeriodosProgramacionDTO item);
        Task<bool> Editar_SIRE_CatTipoObservador(SIRE_CatTipoObservadorDTO item);
        Task<List<SIRE_CatTipoObservadorDTO>> Leer_SIRE_CatTipoObservador();
        Task<List<SIRE_CatTipoObservadorDTO>> Leer_SIRE_CatTipoObservador_Activo();
        Task<bool> Registro_SIRE_CatTipoObservador(SIRE_CatTipoObservadorDTO item);
        Task<bool> Editar_SIRE_CatTipoRegistroRiesgo(SIRE_CatTipoRegistroRiesgoDTO item);
        Task<List<SIRE_CatTipoRegistroRiesgoDTO>> Leer_SIRE_CatTipoRegistroRiesgo();
        Task<List<SIRE_CatTipoRegistroRiesgoDTO>> Leer_SIRE_CatTipoRegistroRiesgo_Activo();
        Task<bool> Registro_SIRE_CatTipoRegistroRiesgo(SIRE_CatTipoRegistroRiesgoDTO item);
        Task<bool> Editar_SIRE_CatTipoRiesgo(SIRE_CatTipoRiesgoDTO item);
        Task<List<SIRE_CatTipoRiesgoDTO>> Leer_SIRE_CatTipoRiesgo();
        Task<List<SIRE_CatTipoRiesgoDTO>> Leer_SIRE_CatTipoRiesgo_Activo();
        Task<bool> Registro_SIRE_CatTipoRiesgo(SIRE_CatTipoRiesgoDTO item);
    }
}

