using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatDireccionResponsableDTO
{
    public int iCveDireccionResponsable { get; set; }

    public string cDescDireccionResponsable { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_CatPreguntaDTO> CECIP_CatPregunta { get; set; } = new List<CECIP_CatPreguntaDTO>();
}
