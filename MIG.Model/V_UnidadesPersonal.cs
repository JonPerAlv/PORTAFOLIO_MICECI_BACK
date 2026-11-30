using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class V_UnidadesPersonal
{
    public int? iCveRegistroPersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public int iCveUnica { get; set; }

    public int? iCveCatEstatusPersonal { get; set; }

    public string? cDescEstatusUnidad { get; set; }
}
