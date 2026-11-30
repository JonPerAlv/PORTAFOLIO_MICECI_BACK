using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_CatEstatusRegistro
{
    public int iCveEstatus { get; set; }

    public string? cDescLocal { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_Registro> SIRE_Registro { get; set; } = new List<SIRE_Registro>();

    public virtual ICollection<SIRE_RegistroEliminado> SIRE_RegistroEliminado { get; set; } = new List<SIRE_RegistroEliminado>();

    public virtual ICollection<SIRE_RegistroFirma> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirma>();

    public virtual ICollection<SIRE_RegistroFirmaEliminados> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminados>();

    public virtual ICollection<SIRE_RegistroGeneral> SIRE_RegistroGeneral { get; set; } = new List<SIRE_RegistroGeneral>();
}
