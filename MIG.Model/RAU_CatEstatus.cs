using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatEstatus
{
    public int iCveEstatus { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_Notificacion> RAU_Notificacion { get; set; } = new List<RAU_Notificacion>();
}
