using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_Notificacion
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

    public virtual ICollection<RAU_Observaciones> RAU_Observaciones { get; set; } = new List<RAU_Observaciones>();

    public virtual ICollection<RAU_ReporteAccAgente> RAU_ReporteAccAgente { get; set; } = new List<RAU_ReporteAccAgente>();

    public virtual ICollection<RAU_ReporteAccComoOcurrio> RAU_ReporteAccComoOcurrio { get; set; } = new List<RAU_ReporteAccComoOcurrio>();

    public virtual ICollection<RAU_ReporteAccConsecuencia> RAU_ReporteAccConsecuencia { get; set; } = new List<RAU_ReporteAccConsecuencia>();

    public virtual ICollection<RAU_ReporteAccSitAnatLes> RAU_ReporteAccSitAnatLes { get; set; } = new List<RAU_ReporteAccSitAnatLes>();

    public virtual ICollection<RAU_ReporteAtnMedica> RAU_ReporteAtnMedica { get; set; } = new List<RAU_ReporteAtnMedica>();

    public virtual ICollection<RAU_ReporteAtnMedicaIndicaciones> RAU_ReporteAtnMedicaIndicaciones { get; set; } = new List<RAU_ReporteAtnMedicaIndicaciones>();

    public virtual ICollection<RAU_ReporteAtnMedicaProfSalud> RAU_ReporteAtnMedicaProfSalud { get; set; } = new List<RAU_ReporteAtnMedicaProfSalud>();

    public virtual ICollection<RAU_ReporteAtnMedicaSecSalud> RAU_ReporteAtnMedicaSecSalud { get; set; } = new List<RAU_ReporteAtnMedicaSecSalud>();

    public virtual ICollection<RAU_ReporteCierre> RAU_ReporteCierre { get; set; } = new List<RAU_ReporteCierre>();

    public virtual ICollection<RAU_ReporteCierreComplicacion> RAU_ReporteCierreComplicacion { get; set; } = new List<RAU_ReporteCierreComplicacion>();

    public virtual ICollection<RAU_ReporteSeguimientos> RAU_ReporteSeguimientos { get; set; } = new List<RAU_ReporteSeguimientos>();

    public virtual ICollection<RAU_ReporteSignosSintomas> RAU_ReporteSignosSintomas { get; set; } = new List<RAU_ReporteSignosSintomas>();

    public virtual ICollection<RAU_ReporteSospMaltrato> RAU_ReporteSospMaltrato { get; set; } = new List<RAU_ReporteSospMaltrato>();

    public virtual ICollection<RAU_ReporteSospMaltratoAgresor> RAU_ReporteSospMaltratoAgresor { get; set; } = new List<RAU_ReporteSospMaltratoAgresor>();

    public virtual ICollection<RAU_ReporteSospMaltratoSitAnatLes> RAU_ReporteSospMaltratoSitAnatLes { get; set; } = new List<RAU_ReporteSospMaltratoSitAnatLes>();

    public virtual ICollection<RAU_ReporteSospMaltratoTipoLesion> RAU_ReporteSospMaltratoTipoLesion { get; set; } = new List<RAU_ReporteSospMaltratoTipoLesion>();

    public virtual RAU_CatActividad iCveActividadNavigation { get; set; } = null!;

    public virtual RAU_CatClasificacion? iCveClasificacionNavigation { get; set; }

    public virtual RAU_CatEstatus iCveEstatusNavigation { get; set; } = null!;

    public virtual RAU_CatLugarEvento iCveLugarEventoNavigation { get; set; } = null!;

    public virtual Persona iCveRegistroPersonaNavigation { get; set; } = null!;

    public virtual CatSalas? iCveSalaNavigation { get; set; }

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
