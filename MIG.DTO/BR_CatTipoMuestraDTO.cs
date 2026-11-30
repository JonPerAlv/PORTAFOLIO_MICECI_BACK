using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatTipoMuestraDTO
{
    public int iCveTipoMuestra { get; set; }

    public string cDescTipoMuestra { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();
}
