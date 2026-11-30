using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato
{
    public interface IRAU_CatalogosService
    {
        Task<bool> Editar_RAU_CatActividad(RAU_CatActividadDTO item);
        Task<List<RAU_CatActividadDTO>> Leer_RAU_CatActividad();
        Task<List<RAU_CatActividadDTO>> Leer_RAU_CatActividad_Activo();
        Task<bool> Registro_RAU_CatActividad(RAU_CatActividadDTO item);
        Task<bool> Editar_RAU_CatAgente(RAU_CatAgenteDTO item);
        Task<List<RAU_CatAgenteDTO>> Leer_RAU_CatAgente();
        Task<List<RAU_CatAgenteDTO>> Leer_RAU_CatAgente_Activo();
        Task<bool> Registro_RAU_CatAgente(RAU_CatAgenteDTO item);
        Task<bool> Editar_RAU_CatAgresor(RAU_CatAgresorDTO item);
        Task<List<RAU_CatAgresorDTO>> Leer_RAU_CatAgresor();
        Task<List<RAU_CatAgresorDTO>> Leer_RAU_CatAgresor_Activo();
        Task<bool> Registro_RAU_CatAgresor(RAU_CatAgresorDTO item);
        Task<bool> Editar_RAU_CatCalificaciones(RAU_CatCalificacionesDTO item);
        Task<List<RAU_CatCalificacionesDTO>> Leer_RAU_CatCalificaciones();
        Task<List<RAU_CatCalificacionesDTO>> Leer_RAU_CatCalificaciones_Activo();
        Task<bool> Registro_RAU_CatCalificaciones(RAU_CatCalificacionesDTO item);
        Task<bool> Editar_RAU_CatCampos(RAU_CatCamposDTO item);
        Task<List<RAU_CatCamposDTO>> Leer_RAU_CatCampos();
        Task<List<RAU_CatCamposDTO>> Leer_RAU_CatCampos_Activo();
        Task<bool> Registro_RAU_CatCampos(RAU_CatCamposDTO item);
        Task<bool> Editar_RAU_CatClasificacion(RAU_CatClasificacionDTO item);
        Task<List<RAU_CatClasificacionDTO>> Leer_RAU_CatClasificacion();
        Task<List<RAU_CatClasificacionDTO>> Leer_RAU_CatClasificacion_Activo();
        Task<bool> Registro_RAU_CatClasificacion(RAU_CatClasificacionDTO item);
        Task<bool> Editar_RAU_CatClasificacionAtencion(RAU_CatClasificacionAtencionDTO item);
        Task<List<RAU_CatClasificacionAtencionDTO>> Leer_RAU_CatClasificacionAtencion();
        Task<List<RAU_CatClasificacionAtencionDTO>> Leer_RAU_CatClasificacionAtencion_Activo();
        Task<bool> Registro_RAU_CatClasificacionAtencion(RAU_CatClasificacionAtencionDTO item);
        Task<bool> Editar_RAU_CatComplicacion(RAU_CatComplicacionDTO item);
        Task<List<RAU_CatComplicacionDTO>> Leer_RAU_CatComplicacion();
        Task<List<RAU_CatComplicacionDTO>> Leer_RAU_CatComplicacion_Activo();
        Task<bool> Registro_RAU_CatComplicacion(RAU_CatComplicacionDTO item);
        Task<bool> Editar_RAU_CatConsecuencia(RAU_CatConsecuenciaDTO item);
        Task<List<RAU_CatConsecuenciaDTO>> Leer_RAU_CatConsecuencia();
        Task<List<RAU_CatConsecuenciaDTO>> Leer_RAU_CatConsecuencia_Activo();
        Task<bool> Registro_RAU_CatConsecuencia(RAU_CatConsecuenciaDTO item);
        Task<bool> Editar_RAU_CatEstatus(RAU_CatEstatusDTO item);
        Task<List<RAU_CatEstatusDTO>> Leer_RAU_CatEstatus();
        Task<List<RAU_CatEstatusDTO>> Leer_RAU_CatEstatus_Activo();
        Task<bool> Registro_RAU_CatEstatus(RAU_CatEstatusDTO item);
        Task<bool> Editar_RAU_CatEstatusObservacion(RAU_CatEstatusObservacionDTO item);
        Task<List<RAU_CatEstatusObservacionDTO>> Leer_RAU_CatEstatusObservacion();
        Task<List<RAU_CatEstatusObservacionDTO>> Leer_RAU_CatEstatusObservacion_Activo();
        Task<bool> Registro_RAU_CatEstatusObservacion(RAU_CatEstatusObservacionDTO item);
        Task<bool> Editar_RAU_CatFormaOcurrio(RAU_CatFormaOcurrioDTO item);
        Task<List<RAU_CatFormaOcurrioDTO>> Leer_RAU_CatFormaOcurrio();
        Task<List<RAU_CatFormaOcurrioDTO>> Leer_RAU_CatFormaOcurrio_Activo();
        Task<bool> Registro_RAU_CatFormaOcurrio(RAU_CatFormaOcurrioDTO item);
        Task<bool> Editar_RAU_CatLugarEvento(RAU_CatLugarEventoDTO item);
        Task<List<RAU_CatLugarEventoDTO>> Leer_RAU_CatLugarEvento();
        Task<List<RAU_CatLugarEventoDTO>> Leer_RAU_CatLugarEvento_Activo();
        Task<bool> Registro_RAU_CatLugarEvento(RAU_CatLugarEventoDTO item);
        Task<bool> Editar_RAU_CatNivelAtencion(RAU_CatNivelAtencionDTO item);
        Task<List<RAU_CatNivelAtencionDTO>> Leer_RAU_CatNivelAtencion();
        Task<List<RAU_CatNivelAtencionDTO>> Leer_RAU_CatNivelAtencion_Activo();
        Task<bool> Registro_RAU_CatNivelAtencion(RAU_CatNivelAtencionDTO item);
        Task<bool> Editar_RAU_CatProfesionalSalud(RAU_CatProfesionalSaludDTO item);
        Task<List<RAU_CatProfesionalSaludDTO>> Leer_RAU_CatProfesionalSalud();
        Task<List<RAU_CatProfesionalSaludDTO>> Leer_RAU_CatProfesionalSalud_Activo();
        Task<bool> Registro_RAU_CatProfesionalSalud(RAU_CatProfesionalSaludDTO item);
        Task<bool> Editar_RAU_CatProfesionalSaludIndico(RAU_CatProfesionalSaludIndicoDTO item);
        Task<List<RAU_CatProfesionalSaludIndicoDTO>> Leer_RAU_CatProfesionalSaludIndico();
        Task<List<RAU_CatProfesionalSaludIndicoDTO>> Leer_RAU_CatProfesionalSaludIndico_Activo();
        Task<bool> Registro_RAU_CatProfesionalSaludIndico(RAU_CatProfesionalSaludIndicoDTO item);
        Task<bool> Editar_RAU_CatSeccion(RAU_CatSeccionDTO item);
        Task<List<RAU_CatSeccionDTO>> Leer_RAU_CatSeccion();
        Task<List<RAU_CatSeccionDTO>> Leer_RAU_CatSeccion_Activo();
        Task<bool> Registro_RAU_CatSeccion(RAU_CatSeccionDTO item);
        Task<bool> Editar_RAU_CatSectorSalud(RAU_CatSectorSaludDTO item);
        Task<List<RAU_CatSectorSaludDTO>> Leer_RAU_CatSectorSalud();
        Task<List<RAU_CatSectorSaludDTO>> Leer_RAU_CatSectorSalud_Activo();
        Task<bool> Registro_RAU_CatSectorSalud(RAU_CatSectorSaludDTO item);
        Task<bool> Editar_RAU_CatSignosSintomas(RAU_CatSignosSintomasDTO item);
        Task<List<RAU_CatSignosSintomasDTO>> Leer_RAU_CatSignosSintomas();
        Task<List<RAU_CatSignosSintomasDTO>> Leer_RAU_CatSignosSintomas_Activo();
        Task<bool> Registro_RAU_CatSignosSintomas(RAU_CatSignosSintomasDTO item);
        Task<bool> Editar_RAU_CatSitioAnatomico(RAU_CatSitioAnatomicoDTO item);
        Task<List<RAU_CatSitioAnatomicoDTO>> Leer_RAU_CatSitioAnatomico();
        Task<List<RAU_CatSitioAnatomicoDTO>> Leer_RAU_CatSitioAnatomico_Activo();
        Task<bool> Registro_RAU_CatSitioAnatomico(RAU_CatSitioAnatomicoDTO item);
        Task<bool> Editar_RAU_CatTipoLesion(RAU_CatTipoLesionDTO item);
        Task<List<RAU_CatTipoLesionDTO>> Leer_RAU_CatTipoLesion();
        Task<List<RAU_CatTipoLesionDTO>> Leer_RAU_CatTipoLesion_Activo();
        Task<bool> Registro_RAU_CatTipoLesion(RAU_CatTipoLesionDTO item);
        Task<bool> Editar_RAU_CatTipoObservador(RAU_CatTipoObservadorDTO item);
        Task<List<RAU_CatTipoObservadorDTO>> Leer_RAU_CatTipoObservador();
        Task<List<RAU_CatTipoObservadorDTO>> Leer_RAU_CatTipoObservador_Activo();
        Task<bool> Registro_RAU_CatTipoObservador(RAU_CatTipoObservadorDTO item);
            Task<bool> Editar_RAU_CatDiagnosticoUnificado(RAU_CatDiagnosticoUnificadoDTO item);
        Task<List<RAU_CatDiagnosticoUnificadoDTO>> Leer_RAU_CatDiagnosticoUnificado();
        Task<List<RAU_CatDiagnosticoUnificadoDTO>> Leer_RAU_CatDiagnosticoUnificado_Activo();
        Task<bool> Registro_RAU_CatDiagnosticoUnificado(RAU_CatDiagnosticoUnificadoDTO item);
}
}

