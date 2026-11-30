using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatTipoPersonaDTO
{
    public int iCveTipoPersona { get; set; }

    public string cDescTipoPersona { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();
}
