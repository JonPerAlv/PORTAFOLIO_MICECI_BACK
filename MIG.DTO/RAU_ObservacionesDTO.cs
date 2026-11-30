using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ObservacionesDTO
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

    public virtual RAU_CatCamposDTO? iCveCampoNavigation { get; set; }

    public virtual RAU_CatEstatusObservacionDTO iCveEstatusObservacionNavigation { get; set; } = null!;

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;

    public virtual RAU_CatSeccionDTO iCveSeccionNavigation { get; set; } = null!;

    public virtual RAU_CatTipoObservadorDTO iCveTipoObservadorNavigation { get; set; } = null!;
}
