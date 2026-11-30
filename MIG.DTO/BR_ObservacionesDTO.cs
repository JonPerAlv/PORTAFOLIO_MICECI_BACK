using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_ObservacionesDTO
{
    public int iCveObservacion { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int iCveCampo { get; set; }

    public DateTime dFechaObservacion { get; set; }

    public int iCveTipoObservador { get; set; }

    public string cObservacion { get; set; } = null!;

    public int? iCveEstatusObservacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual BR_RegistroDTO? iCveBroteGeneralNavigation { get; set; }

    public virtual BR_CatCamposDTO iCveCampoNavigation { get; set; } = null!;

    public virtual BR_CatEstatusObservacionDTO? iCveEstatusObservacionNavigation { get; set; }

    public virtual BR_CatTipoObservadorDTO iCveTipoObservadorNavigation { get; set; } = null!;
}
