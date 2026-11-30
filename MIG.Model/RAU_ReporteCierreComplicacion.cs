using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_ReporteCierreComplicacion
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveComplicacion { get; set; }

    public string? cDetalleOtro { get; set; }

    public string? cDictamenCausaFallecimiento { get; set; }

    public string? cDictamenDenuncia { get; set; }

    public string? cFolioMO { get; set; }

    public string? cDenunciaDependencia { get; set; }

    public string? cDenunciaPersona { get; set; }

    public DateTime? dFechaDefuncion { get; set; }

    public DateTime? dFechaDenuncia { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatComplicacion iCveComplicacionNavigation { get; set; } = null!;

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;
}
