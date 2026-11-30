using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatMedioNotificacion
{
    public int iCveMedioNotificacion { get; set; }

    public string cDescMedioNotificacion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public int? iOrdenMuestra { get; set; }

    public virtual ICollection<BR_Registro> BR_RegistroiCveMedioNotificacionDGNavigation { get; set; } = new List<BR_Registro>();

    public virtual ICollection<BR_Registro> BR_RegistroiCveMedioNotificacionRVENavigation { get; set; } = new List<BR_Registro>();
}
