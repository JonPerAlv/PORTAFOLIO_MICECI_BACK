using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_VersionCuestionarioDTO
{
    public int iCveVersion { get; set; }

    public int iSemestre { get; set; }

    public int iAnio { get; set; }

    public string? cDescripcion { get; set; }

    public DateTime dFechaInicioVigencia { get; set; }

    public DateTime? dFechaFinVigencia { get; set; }

    public bool? bActiva { get; set; }

    public DateTime dFechaRegistro { get; set; }
}
