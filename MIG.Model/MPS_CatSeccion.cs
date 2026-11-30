using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_CatSeccion
{
    public int iCveSeccion { get; set; }

    public string cSeccionNumeral { get; set; } = null!;

    public string cSeccionTitulo { get; set; } = null!;

    public bool bActivo { get; set; }

    public byte iOrden { get; set; }

    public virtual ICollection<MPS_CatPregunta> MPS_CatPregunta { get; set; } = new List<MPS_CatPregunta>();
}
