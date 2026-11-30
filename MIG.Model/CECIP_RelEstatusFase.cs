using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_RelEstatusFase
{
    public int iCveEstatus { get; set; }

    public int iCveFase { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_CatEstatusProyecto iCveEstatusNavigation { get; set; } = null!;

    public virtual CECIP_CatFase iCveFaseNavigation { get; set; } = null!;
}
