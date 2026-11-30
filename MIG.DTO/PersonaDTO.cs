using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class PersonaDTO
{
    public int iCveRegistroPersona { get; set; }

    public string cCURP { get; set; } = null!;

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public bool? bCURPCorrecta { get; set; }

    public bool? bCurpValida { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CensoDTO> BR_Censo { get; set; } = new List<BR_CensoDTO>();
}
