using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CatSalas
{
    public int iCveSala { get; set; }

    public string? cDescripcion { get; set; }

    public string? cDescripcionCorta { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Censo> BR_Censo { get; set; } = new List<BR_Censo>();

    public virtual ICollection<BR_MedidasSalaGrupo> BR_MedidasSalaGrupo { get; set; } = new List<BR_MedidasSalaGrupo>();

    public virtual ICollection<RAU_Notificacion> RAU_Notificacion { get; set; } = new List<RAU_Notificacion>();

    public virtual ICollection<RUN_CapacidadxSala> RUN_CapacidadxSala { get; set; } = new List<RUN_CapacidadxSala>();
}
