using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_NotificacionDTO
{
    public int iCveRAUNotificacion { get; set; }

    public int iCveUnica { get; set; }

    public int iCveRegistroPersona { get; set; }

    public int? iCveSala { get; set; }

    public int? iCveClasificacion { get; set; }

    public int iCveLugarEvento { get; set; }

    public int iCveActividad { get; set; }

    public int iCveEstatus { get; set; }

    public int iConsecutivoNino { get; set; }

    public int iConsecutivoGuarderia { get; set; }

    public int iConsecutivoGuarderiaXAnio { get; set; }

    public int iAnio { get; set; }

    public DateTime dFechaIdentificacion { get; set; }

    public string? cMotivo5Dias { get; set; }

    public string cRelatoCircuntanciado { get; set; } = null!;

    public string cHoraIdentificacion { get; set; } = null!;

    public DateTime? dFechaCancelacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string? cFirma { get; set; }

    public string? cObservacionAdicional { get; set; }

    public virtual ICollection<RAU_ObservacionesDTO> RAU_Observaciones { get; set; } = new List<RAU_ObservacionesDTO>();

    public virtual ICollection<RAU_ReporteAccAgenteDTO> RAU_ReporteAccAgente { get; set; } = new List<RAU_ReporteAccAgenteDTO>();

    public virtual ICollection<RAU_ReporteAccComoOcurrioDTO> RAU_ReporteAccComoOcurrio { get; set; } = new List<RAU_ReporteAccComoOcurrioDTO>();

    public virtual ICollection<RAU_ReporteAccConsecuenciaDTO> RAU_ReporteAccConsecuencia { get; set; } = new List<RAU_ReporteAccConsecuenciaDTO>();

    public virtual ICollection<RAU_ReporteAccSitAnatLesDTO> RAU_ReporteAccSitAnatLes { get; set; } = new List<RAU_ReporteAccSitAnatLesDTO>();

    public virtual ICollection<RAU_ReporteAtnMedicaDTO> RAU_ReporteAtnMedica { get; set; } = new List<RAU_ReporteAtnMedicaDTO>();

    public virtual ICollection<RAU_ReporteAtnMedicaIndicacionesDTO> RAU_ReporteAtnMedicaIndicaciones { get; set; } = new List<RAU_ReporteAtnMedicaIndicacionesDTO>();

    public virtual ICollection<RAU_ReporteAtnMedicaProfSaludDTO> RAU_ReporteAtnMedicaProfSalud { get; set; } = new List<RAU_ReporteAtnMedicaProfSaludDTO>();

    public virtual ICollection<RAU_ReporteAtnMedicaSecSaludDTO> RAU_ReporteAtnMedicaSecSalud { get; set; } = new List<RAU_ReporteAtnMedicaSecSaludDTO>();

    public virtual ICollection<RAU_ReporteCierreDTO> RAU_ReporteCierre { get; set; } = new List<RAU_ReporteCierreDTO>();

    public virtual ICollection<RAU_ReporteCierreComplicacionDTO> RAU_ReporteCierreComplicacion { get; set; } = new List<RAU_ReporteCierreComplicacionDTO>();

    public virtual ICollection<RAU_ReporteSeguimientosDTO> RAU_ReporteSeguimientos { get; set; } = new List<RAU_ReporteSeguimientosDTO>();

    public virtual ICollection<RAU_ReporteSignosSintomasDTO> RAU_ReporteSignosSintomas { get; set; } = new List<RAU_ReporteSignosSintomasDTO>();

    public virtual ICollection<RAU_ReporteSospMaltratoDTO> RAU_ReporteSospMaltrato { get; set; } = new List<RAU_ReporteSospMaltratoDTO>();

    public virtual ICollection<RAU_ReporteSospMaltratoAgresorDTO> RAU_ReporteSospMaltratoAgresor { get; set; } = new List<RAU_ReporteSospMaltratoAgresorDTO>();

    public virtual ICollection<RAU_ReporteSospMaltratoSitAnatLesDTO> RAU_ReporteSospMaltratoSitAnatLes { get; set; } = new List<RAU_ReporteSospMaltratoSitAnatLesDTO>();

    public virtual ICollection<RAU_ReporteSospMaltratoTipoLesionDTO> RAU_ReporteSospMaltratoTipoLesion { get; set; } = new List<RAU_ReporteSospMaltratoTipoLesionDTO>();

    public virtual RAU_CatActividadDTO iCveActividadNavigation { get; set; } = null!;

    public virtual RAU_CatClasificacionDTO? iCveClasificacionNavigation { get; set; }

    public virtual RAU_CatEstatusDTO iCveEstatusNavigation { get; set; } = null!;

    public virtual RAU_CatLugarEventoDTO iCveLugarEventoNavigation { get; set; } = null!;

    public virtual PersonaDTO iCveRegistroPersonaNavigation { get; set; } = null!;

    public virtual CatSalasDTO? iCveSalaNavigation { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
