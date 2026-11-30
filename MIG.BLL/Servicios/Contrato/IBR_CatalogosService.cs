using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface IBR_CatalogosService
    {
        Task<bool> Editar_BR_CatCampos(BR_CatCamposDTO item);
        Task<List<BR_CatCamposDTO>> Leer_BR_CatCampos();
        Task<List<BR_CatCamposDTO>> Leer_BR_CatCampos_Activo();
        Task<bool> Registro_BR_CatCampos(BR_CatCamposDTO item);
        Task<bool> Editar_BR_CatCensoEstatus(BR_CatCensoEstatusDTO item);
        Task<List<BR_CatCensoEstatusDTO>> Leer_BR_CatCensoEstatus();
        Task<List<BR_CatCensoEstatusDTO>> Leer_BR_CatCensoEstatus_Activo();
        Task<bool> Registro_BR_CatCensoEstatus(BR_CatCensoEstatusDTO item);
        Task<bool> Editar_BR_CatEstatus(BR_CatEstatusDTO item);
        Task<List<BR_CatEstatusDTO>> Leer_BR_CatEstatus();
        Task<List<BR_CatEstatusDTO>> Leer_BR_CatEstatus_Activo();
        Task<bool> Registro_BR_CatEstatus(BR_CatEstatusDTO item);
        Task<bool> Editar_BR_CatEstatusObservacion(BR_CatEstatusObservacionDTO item);
        Task<List<BR_CatEstatusObservacionDTO>> Leer_BR_CatEstatusObservacion();
        Task<List<BR_CatEstatusObservacionDTO>> Leer_BR_CatEstatusObservacion_Activo();
        Task<bool> Registro_BR_CatEstatusObservacion(BR_CatEstatusObservacionDTO item);
        Task<bool> Editar_BR_CatFactorRiesgo(BR_CatFactorRiesgoDTO item);
        Task<List<BR_CatFactorRiesgoDTO>> Leer_BR_CatFactorRiesgo();
        Task<List<BR_CatFactorRiesgoDTO>> Leer_BR_CatFactorRiesgo_Activo();
        Task<bool> Registro_BR_CatFactorRiesgo(BR_CatFactorRiesgoDTO item);
        Task<bool> Editar_BR_CatFuenteContagio(BR_CatFuenteContagioDTO item);
        Task<List<BR_CatFuenteContagioDTO>> Leer_BR_CatFuenteContagio();
        Task<List<BR_CatFuenteContagioDTO>> Leer_BR_CatFuenteContagio_Activo();
        Task<bool> Registro_BR_CatFuenteContagio(BR_CatFuenteContagioDTO item);
        Task<bool> Editar_BR_CatHerramienta(BR_CatHerramientaDTO item);
        Task<List<BR_CatHerramientaDTO>> Leer_BR_CatHerramienta();
        Task<List<BR_CatHerramientaDTO>> Leer_BR_CatHerramienta_Activo();
        Task<bool> Registro_BR_CatHerramienta(BR_CatHerramientaDTO item);
        Task<bool> Editar_BR_CatMedidasAccion(BR_CatMedidasAccionDTO item);
        Task<List<BR_CatMedidasAccionDTO>> Leer_BR_CatMedidasAccion();
        Task<List<BR_CatMedidasAccionDTO>> Leer_BR_CatMedidasAccion_Activo();
        Task<bool> Registro_BR_CatMedidasAccion(BR_CatMedidasAccionDTO item);
        Task<bool> Editar_BR_CatMedidasInstrucciones(BR_CatMedidasInstruccionesDTO item);
        Task<List<BR_CatMedidasInstruccionesDTO>> Leer_BR_CatMedidasInstrucciones();
        Task<List<BR_CatMedidasInstruccionesDTO>> Leer_BR_CatMedidasInstrucciones_Activo();
        Task<bool> Registro_BR_CatMedidasInstrucciones(BR_CatMedidasInstruccionesDTO item);
        Task<bool> Editar_BR_CatMedioNotificacion(BR_CatMedioNotificacionDTO item);
        Task<List<BR_CatMedioNotificacionDTO>> Leer_BR_CatMedioNotificacion();
        Task<List<BR_CatMedioNotificacionDTO>> Leer_BR_CatMedioNotificacion_Activo();
        Task<bool> Registro_BR_CatMedioNotificacion(BR_CatMedioNotificacionDTO item);
        Task<bool> Editar_BR_CatPatologia(BR_CatPatologiaDTO item);
        Task<List<BR_CatPatologiaDTO>> Leer_BR_CatPatologia();
        Task<List<BR_CatPatologiaDTO>> Leer_BR_CatPatologia_Activo();
        Task<List<BR_CatPatologiaDTO>> Leer_BR_CatPatologia_Resumida();
        Task<List<BR_CatDiagnosticoUnificadoDTO>> Leer_BR_CatDiagnosticoUnificado_Activo();
        Task<List<BR_CatDiagnosticoUnificadoDTO>> Leer_BR_CatDiagnosticoUnificado();
        Task<bool> Registro_BR_CatDiagnosticoUnificado(BR_CatDiagnosticoUnificadoDTO item);
        Task<bool> Editar_BR_CatDiagnosticoUnificado(BR_CatDiagnosticoUnificadoDTO item);
        Task<bool> Registro_BR_CatPatologia(BR_CatPatologiaDTO item);
        Task<bool> Editar_BR_CatSeccion(BR_CatSeccionDTO item);
        Task<List<BR_CatSeccionDTO>> Leer_BR_CatSeccion();
        Task<List<BR_CatSeccionDTO>> Leer_BR_CatSeccion_Activo();
        Task<bool> Registro_BR_CatSeccion(BR_CatSeccionDTO item);
        Task<bool> Editar_BR_CatTipoManejo(BR_CatTipoManejoDTO item);
        Task<List<BR_CatTipoManejoDTO>> Leer_BR_CatTipoManejo();
        Task<List<BR_CatTipoManejoDTO>> Leer_BR_CatTipoManejo_Activo();
        Task<bool> Registro_BR_CatTipoManejo(BR_CatTipoManejoDTO item);
        Task<bool> Editar_BR_CatTipoMuestra(BR_CatTipoMuestraDTO item);
        Task<List<BR_CatTipoMuestraDTO>> Leer_BR_CatTipoMuestra();
        Task<List<BR_CatTipoMuestraDTO>> Leer_BR_CatTipoMuestra_Activo();
        Task<bool> Registro_BR_CatTipoMuestra(BR_CatTipoMuestraDTO item);
        Task<bool> Editar_BR_CatTipoObservador(BR_CatTipoObservadorDTO item);
        Task<List<BR_CatTipoObservadorDTO>> Leer_BR_CatTipoObservador();
        Task<List<BR_CatTipoObservadorDTO>> Leer_BR_CatTipoObservador_Activo();
        Task<bool> Registro_BR_CatTipoObservador(BR_CatTipoObservadorDTO item);
        Task<bool> Editar_BR_CatTipoPersona(BR_CatTipoPersonaDTO item);
        Task<List<BR_CatTipoPersonaDTO>> Leer_BR_CatTipoPersona();
        Task<List<BR_CatTipoPersonaDTO>> Leer_BR_CatTipoPersona_Activo();
        Task<bool> Registro_BR_CatTipoPersona(BR_CatTipoPersonaDTO item);
    }
}

