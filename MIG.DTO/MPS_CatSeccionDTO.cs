using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_CatSeccionDTO
{
    public int iCveSeccion { get; set; }

    public string cSeccionNumeral { get; set; } = null!;

    public string cSeccionTitulo { get; set; } = null!;

    public bool bActivo { get; set; }

    public byte iOrden { get; set; }

    //public virtual ICollection<MPS_CatPreguntaDTO> MPS_CatPregunta { get; set; } = new List<MPS_CatPreguntaDTO>();
}
