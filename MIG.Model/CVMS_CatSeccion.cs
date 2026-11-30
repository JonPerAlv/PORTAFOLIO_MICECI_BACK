using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatSeccion
{
    public int iCveSeccion { get; set; }

    public string cSeccionNumeral { get; set; } = null!;

    public string cSeccionTitulo { get; set; } = null!;

    public bool bActivo { get; set; }

    public int iOrden { get; set; }

    public virtual ICollection<CVMS_CatSubSeccion> CVMS_CatSubSeccion { get; set; } = new List<CVMS_CatSubSeccion>();
}
