using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_CatEstatusFirma
{
    public int iCveEstatus { get; set; }

    public string? cDescEstatusFirma { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_RegistroFirma> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirma>();

    public virtual ICollection<SIRE_RegistroFirmaEliminados> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminados>();
}
