using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatTipoManejoDTO
{
    public int iCveTipoManejo { get; set; }

    public string cDescTipoManejo { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();
}
