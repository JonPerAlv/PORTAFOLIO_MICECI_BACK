using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatEstatusProyecto
{
    public int iCveEstatusProyecto { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public int? iOrden { get; set; }

    public virtual ICollection<CECIP_CatEstatusTransicion> CECIP_CatEstatusTransicioniCveCatEstatusTransicionNavigation { get; set; } = new List<CECIP_CatEstatusTransicion>();

    public virtual ICollection<CECIP_CatEstatusTransicion> CECIP_CatEstatusTransicioniCveEstatusDestinoNavigation { get; set; } = new List<CECIP_CatEstatusTransicion>();

    public virtual ICollection<CECIP_HistorialEstatus> CECIP_HistorialEstatusiCveEstatusAnteriorNavigation { get; set; } = new List<CECIP_HistorialEstatus>();

    public virtual ICollection<CECIP_HistorialEstatus> CECIP_HistorialEstatusiCveEstatusNuevoNavigation { get; set; } = new List<CECIP_HistorialEstatus>();

    public virtual ICollection<CECIP_Proyecto> CECIP_Proyecto { get; set; } = new List<CECIP_Proyecto>();

    public virtual ICollection<CECIP_RelEstatusFase> CECIP_RelEstatusFase { get; set; } = new List<CECIP_RelEstatusFase>();
}
