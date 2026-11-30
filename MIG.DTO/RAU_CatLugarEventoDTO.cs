using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatLugarEventoDTO
{
    public int iCveLugarEvento { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_NotificacionDTO> RAU_Notificacion { get; set; } = new List<RAU_NotificacionDTO>();
}
