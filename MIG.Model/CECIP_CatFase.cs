using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatFase
{
    public int iCveFase { get; set; }

    public string cDescripcion { get; set; } = null!;

    public string? cColor { get; set; }

    public int iOrden { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<CECIP_CatSeccion> CECIP_CatSeccion { get; set; } = new List<CECIP_CatSeccion>();

    public virtual ICollection<CECIP_RelEstatusFase> CECIP_RelEstatusFase { get; set; } = new List<CECIP_RelEstatusFase>();
}
