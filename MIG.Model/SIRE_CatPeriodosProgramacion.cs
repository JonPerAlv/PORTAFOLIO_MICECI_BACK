using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_CatPeriodosProgramacion
{
    public int iCveCatPeriodosProgramacion { get; set; }

    public DateTime? dFechaInicio { get; set; }

    public DateTime? dFechaFin { get; set; }

    public DateTime? dFechaExtension { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_RegistroFirma> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirma>();

    public virtual ICollection<SIRE_RegistroFirmaEliminados> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminados>();
}
