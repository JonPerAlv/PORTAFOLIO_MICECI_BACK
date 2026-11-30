using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_CorreosNotificacionDTO
{
    public int iCveCorreosNotificacion { get; set; }

    public string cCveDelegacion { get; set; } = null!;

    public string cCorreo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual CatDelegacionesDTO cCveDelegacionNavigation { get; set; } = null!;
}
