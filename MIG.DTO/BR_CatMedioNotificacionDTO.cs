using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatMedioNotificacionDTO
{
    public int iCveMedioNotificacion { get; set; }

    public string cDescMedioNotificacion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public int? iOrdenMuestra { get; set; }

    public virtual ICollection<BR_RegistroDTO> BR_RegistroiCveMedioNotificacionDGNavigation { get; set; } = new List<BR_RegistroDTO>();

    public virtual ICollection<BR_RegistroDTO> BR_RegistroiCveMedioNotificacionRVENavigation { get; set; } = new List<BR_RegistroDTO>();
}
