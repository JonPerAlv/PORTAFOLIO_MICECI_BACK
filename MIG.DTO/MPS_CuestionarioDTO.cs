using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_CuestionarioDTO
{
    public int iCveCuestionario { get; set; }

    public DateTime dFechaInicia { get; set; }

    public DateTime? dFechaFin { get; set; }

    public bool bActiva { get; set; }

    public int? iTotalPreguntas { get; set; }

    public string? cDescripcion { get; set; }

    public int? iCveCuestionarioOrigen { get; set; }

    public bool? bClonar { get; set; }
}
