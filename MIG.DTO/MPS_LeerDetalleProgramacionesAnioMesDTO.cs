using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_LeerDetalleProgramacionesAnioMesDTO
{
    public int? iCveUnica { get; set; }
    public string? cCveDelegacion { get; set; }
    public string? cDelegacion { get; set; }
    public string? cCveLocalidad { get; set; }
    public string? cLocalidad { get; set; }
    public string? cCveEsquema { get; set; }
    public string? cCveNumeroUnidad { get; set; }
    public string? cNombreGuarderia { get; set; }
    public int? iCveVisita { get; set; }
    public string? cEventos { get; set; }
}
