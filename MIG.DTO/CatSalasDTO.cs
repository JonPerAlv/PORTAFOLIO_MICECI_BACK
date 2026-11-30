using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatSalasDTO
{
    public int iCveSala { get; set; }

    public string? cDescripcion { get; set; }

    public string? cDescripcionCorta { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();

    public virtual ICollection<BR_MedidasSalaGrupoDTO> BR_MedidasSalaGrupo { get; set; } = new List<BR_MedidasSalaGrupoDTO>();

    public virtual ICollection<RAU_NotificacionDTO> RAU_Notificacion { get; set; } = new List<RAU_NotificacionDTO>();

    public virtual ICollection<RUN_CapacidadxSalaDTO> RUN_CapacidadxSala { get; set; } = new List<RUN_CapacidadxSalaDTO>();
}
