using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatPatologiaDTO
{
    public int iCvePatologia { get; set; }

    public string cDescPatologia { get; set; } = null!;

    public int? iEPIClave { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public bool? bPatologiaResumida { get; set; }

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();
}
