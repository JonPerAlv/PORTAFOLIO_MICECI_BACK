using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_RegistroDTO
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

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();

    public virtual ICollection<BR_FactoresIdentificadosDTO> BR_FactoresIdentificados { get; set; } = new List<BR_FactoresIdentificadosDTO>();

    public virtual ICollection<BR_MedidasIdentificadasMEDTO> BR_MedidasIdentificadasME { get; set; } = new List<BR_MedidasIdentificadasMEDTO>();

    public virtual ICollection<BR_MedidasIdentificadasMGDTO> BR_MedidasIdentificadasMG { get; set; } = new List<BR_MedidasIdentificadasMGDTO>();

    public virtual ICollection<BR_MedidasSalaGrupoDTO> BR_MedidasSalaGrupo { get; set; } = new List<BR_MedidasSalaGrupoDTO>();

    public virtual ICollection<BR_ObservacionesDTO> BR_Observaciones { get; set; } = new List<BR_ObservacionesDTO>();

    public virtual BR_CatEstatusDTO? iCveCatEstatusNavigation { get; set; }

    public virtual BR_CatFuenteContagioDTO? iCveFuenteContagioNavigation { get; set; }

    public virtual BR_CatMedioNotificacionDTO? iCveMedioNotificacionDGNavigation { get; set; }

    public virtual BR_CatMedioNotificacionDTO? iCveMedioNotificacionRVENavigation { get; set; }
}
