using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_BR_CensoPersonasDTO
{
    public int iCveCenso { get; set; }

    public int? iCveBroteGeneral { get; set; }

    public int? iCveTipoPersona { get; set; }

    public string? cTipoPersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public int iAniosAlCenso { get; set; }

    public int iMesesAlCenso { get; set; }

    public DateTime? dFechaInicioSintomas { get; set; }

    public int? iCveEstatusCenso { get; set; }

    public string? cEstatusCenso { get; set; }

    public DateTime? dFechaRegistro { get; set; }
}
