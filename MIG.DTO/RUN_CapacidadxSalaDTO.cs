using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RUN_CapacidadxSalaDTO
{
    public int iCveUnica { get; set; }

    public string cCveDelegacion { get; set; } = null!;

    public string cCveLocalidad { get; set; } = null!;

    public string cCveEsquema { get; set; } = null!;

    public string cCveNumeroUnidad { get; set; } = null!;

    public string cCveTurno { get; set; } = null!;

    public int iCveSala { get; set; }

    public int? iCapacidadInstalada { get; set; }

    public int? iCapacidadInscripcion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual CatSalasDTO iCveSalaNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
