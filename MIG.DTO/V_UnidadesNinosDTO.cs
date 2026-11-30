using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_UnidadesNinosDTO
{
    public int? iCveRegistroPersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public int iCveUnica { get; set; }

    public int? iCveCatEstatusNino { get; set; }

    public string? cDescEstatusUnidad { get; set; }

    public string? cDiagnosticoIngreso { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public DateTime? dFechaBaja { get; set; }
}
