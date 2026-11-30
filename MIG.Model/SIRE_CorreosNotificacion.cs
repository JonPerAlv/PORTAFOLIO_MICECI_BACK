using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_CorreosNotificacion
{
    public int iCveCorreosNotificacion { get; set; }

    public string cCveDelegacion { get; set; } = null!;

    public string cCorreo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual CatDelegaciones cCveDelegacionNavigation { get; set; } = null!;
}
