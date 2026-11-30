using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CensoDTO
{
    public int iCveCenso { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int? iCveRegistroPersona { get; set; }

    public int? iCveSala { get; set; }

    public int? iCveTipoManejo { get; set; }

    public int? iCveTipoMuestra { get; set; }

    public int? iCveTipoPersona { get; set; }

    public int iAniosAlCenso { get; set; }

    public int iMesesAlCenso { get; set; }

    public string? cNSS { get; set; }

    public string? cDescPuesto { get; set; }

    public string? cOtraTipoMuestra { get; set; }

    public string? cResultadoLaboratorio { get; set; }

    public string? cDiagnosticoFinal { get; set; }

    public string? cObservaciones { get; set; }

    public DateTime? dFechaInicioSintomas { get; set; }

    public DateTime? dFechaAtencionMedica { get; set; }

    public bool? bTomoMuestra { get; set; }

    public DateTime? dFechaMuestra { get; set; }

    public bool? bReingresoGuarderia { get; set; }

    public DateTime? dFechaReingresoGuarderia { get; set; }

    public bool? bDefuncion { get; set; }

    public DateTime? dFechaDefuncion { get; set; }

    public int? iCveEstatusCenso { get; set; }

    public DateTime? dFechaConfirmacion { get; set; }

    public int? iCvePatologia { get; set; }

    public bool? bHospSecSalIMSS { get; set; }

    public string? cHospSecSalIMSS { get; set; }

    public bool? bHospSecSalPriv { get; set; }

    public string? cHospSecSalPriv { get; set; }

    public bool? bHospSecSalOtro { get; set; }

    public string? cHospSecSalOtro { get; set; }

    public DateTime? dHospFechaIngreso { get; set; }

    public DateTime? dHospFechaEgreso { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveBroteGeneralFK { get; set; }

    public virtual BR_RegistroDTO? iCveBroteGeneralNavigation { get; set; }

    public virtual BR_CatCensoEstatusDTO? iCveEstatusCensoNavigation { get; set; }

    public virtual BR_CatPatologiaDTO? iCvePatologiaNavigation { get; set; }

    public virtual PersonaDTO? iCveRegistroPersonaNavigation { get; set; }

    public virtual CatSalasDTO? iCveSalaNavigation { get; set; }

    public virtual BR_CatTipoManejoDTO? iCveTipoManejoNavigation { get; set; }

    public virtual BR_CatTipoMuestraDTO? iCveTipoMuestraNavigation { get; set; }

    public virtual BR_CatTipoPersonaDTO? iCveTipoPersonaNavigation { get; set; }
}
