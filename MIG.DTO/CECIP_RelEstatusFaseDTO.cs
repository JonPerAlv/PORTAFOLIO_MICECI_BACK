using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_RelEstatusFaseDTO
{
    public int iCveEstatus { get; set; }

    public int iCveFase { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_CatEstatusProyectoDTO iCveEstatusNavigation { get; set; } = null!;

    public virtual CECIP_CatFaseDTO iCveFaseNavigation { get; set; } = null!;
}
