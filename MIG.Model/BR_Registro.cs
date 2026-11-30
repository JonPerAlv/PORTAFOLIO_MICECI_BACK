using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_Registro
{
    public int iCveBroteGeneral { get; set; }

    public int iCveUnica { get; set; }

    public int iCveBroteGuarderia { get; set; }

    public int iCvePatologia { get; set; }

    public int? iCveFuenteContagio { get; set; }

    public int? iCveCatEstatus { get; set; }

    public int? iCveMedioNotificacionRVE { get; set; }

    public int? iCveMedioNotificacionDG { get; set; }

    public DateTime? dFechaNotificacionUMF { get; set; }

    public DateTime? dFechaNotificacionDG { get; set; }

    public DateTime? dFechaInicioSintomasPrimerCaso { get; set; }

    public DateTime? dFechaInicioBrote { get; set; }

    public DateTime? dFechaUltimoCaso { get; set; }

    public DateTime? dFechaCierreBrote { get; set; }

    public DateTime? dFechaVisitaRVE { get; set; }

    public DateTime? dCierreGuarderiaInicio { get; set; }

    public DateTime? dCierreGuarderiaTermino { get; set; }

    public string? cOtroMedioNotificacionRVE { get; set; }

    public string? cOtroMedioNotificacionDG { get; set; }

    public string? cOtraPatologia { get; set; }

    public string? cOtraFuenteContagio { get; set; }

    public string? cObservacionesAdicionales { get; set; }

    public bool? bVisitaRVE { get; set; }

    public bool? bCierreGuarderia { get; set; }

    public bool? bAislamientoSalas { get; set; }

    public bool? bCierreTempSalas { get; set; }

    public bool? bEnvioEvidencias { get; set; }

    public bool? bCasoAislado { get; set; }

    public string? cFirma { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public virtual ICollection<BR_Censo> BR_Censo { get; set; } = new List<BR_Censo>();

    public virtual ICollection<BR_FactoresIdentificados> BR_FactoresIdentificados { get; set; } = new List<BR_FactoresIdentificados>();

    public virtual ICollection<BR_MedidasIdentificadasME> BR_MedidasIdentificadasME { get; set; } = new List<BR_MedidasIdentificadasME>();

    public virtual ICollection<BR_MedidasIdentificadasMG> BR_MedidasIdentificadasMG { get; set; } = new List<BR_MedidasIdentificadasMG>();

    public virtual ICollection<BR_MedidasSalaGrupo> BR_MedidasSalaGrupo { get; set; } = new List<BR_MedidasSalaGrupo>();

    public virtual ICollection<BR_Observaciones> BR_Observaciones { get; set; } = new List<BR_Observaciones>();

    public virtual BR_CatEstatus? iCveCatEstatusNavigation { get; set; }

    public virtual BR_CatFuenteContagio? iCveFuenteContagioNavigation { get; set; }

    public virtual BR_CatMedioNotificacion? iCveMedioNotificacionDGNavigation { get; set; }

    public virtual BR_CatMedioNotificacion? iCveMedioNotificacionRVENavigation { get; set; }
}
