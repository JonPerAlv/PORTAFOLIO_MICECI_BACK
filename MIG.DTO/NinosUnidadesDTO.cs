using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class NinosUnidadesDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public int iCveRegistroPersona { get; set; }

    public int? iCveCatEstatusNino { get; set; }

    public string? cDiagnosticoIngreso { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string? cCURP { get; set; }
    
    public string? cNombre { get; set; }
    
    public string? cPrimerApellido { get; set; }
    
    public string? cSegundoApellido { get; set; }

    public virtual CatEstatusNinoDTO? iCveCatEstatusNinoNavigation { get; set; }

    public virtual PersonaDTO iCveRegistroPersonaNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
