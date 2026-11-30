using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatFuenteContagioDTO
{
    public int iCveFuenteContagio { get; set; }

    public string cDescFuenteContagio { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_RegistroDTO> BR_Registro { get; set; } = new List<BR_RegistroDTO>();
}
