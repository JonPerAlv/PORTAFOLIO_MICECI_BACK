using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_Observaciones
{
    public int iCveObservacion { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveSeccion { get; set; }

    public int iCveTipoObservador { get; set; }

    public int iCveEstatusObservacion { get; set; }

    public int? iCveCampo { get; set; }

    public string? cObservacion { get; set; }

    public DateTime dFechaObservacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatCampos? iCveCampoNavigation { get; set; }

    public virtual RAU_CatEstatusObservacion iCveEstatusObservacionNavigation { get; set; } = null!;

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;

    public virtual RAU_CatSeccion iCveSeccionNavigation { get; set; } = null!;

    public virtual RAU_CatTipoObservador iCveTipoObservadorNavigation { get; set; } = null!;
}
