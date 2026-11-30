using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_Observaciones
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

    public virtual BR_Registro? iCveBroteGeneralNavigation { get; set; }

    public virtual BR_CatCampos iCveCampoNavigation { get; set; } = null!;

    public virtual BR_CatEstatusObservacion? iCveEstatusObservacionNavigation { get; set; }

    public virtual BR_CatTipoObservador iCveTipoObservadorNavigation { get; set; } = null!;
}
