using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatEstatusProyectoDTO
{
    public int iCveEstatusProyecto { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public int? iOrden { get; set; }

    public virtual ICollection<CECIP_CatEstatusTransicionDTO> CECIP_CatEstatusTransicioniCveCatEstatusTransicionNavigation { get; set; } = new List<CECIP_CatEstatusTransicionDTO>();

    public virtual ICollection<CECIP_CatEstatusTransicionDTO> CECIP_CatEstatusTransicioniCveEstatusDestinoNavigation { get; set; } = new List<CECIP_CatEstatusTransicionDTO>();

    public virtual ICollection<CECIP_HistorialEstatusDTO> CECIP_HistorialEstatusiCveEstatusAnteriorNavigation { get; set; } = new List<CECIP_HistorialEstatusDTO>();

    public virtual ICollection<CECIP_HistorialEstatusDTO> CECIP_HistorialEstatusiCveEstatusNuevoNavigation { get; set; } = new List<CECIP_HistorialEstatusDTO>();

    public virtual ICollection<CECIP_ProyectoDTO> CECIP_Proyecto { get; set; } = new List<CECIP_ProyectoDTO>();

    public virtual ICollection<CECIP_RelEstatusFaseDTO> CECIP_RelEstatusFase { get; set; } = new List<CECIP_RelEstatusFaseDTO>();
}
