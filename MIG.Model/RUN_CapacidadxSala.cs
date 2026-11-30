using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RUN_CapacidadxSala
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

    public virtual CatSalas iCveSalaNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
