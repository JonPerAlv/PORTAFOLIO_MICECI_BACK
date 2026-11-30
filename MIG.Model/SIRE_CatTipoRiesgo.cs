using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_CatTipoRiesgo
{
    public int iCveCatTipoRiesgo { get; set; }

    public string? cDescTipoRiesgo { get; set; }

    public bool? bActivo { get; set; }

    public string? cImagen { get; set; }

    public virtual ICollection<SIRE_Registro> SIRE_Registro { get; set; } = new List<SIRE_Registro>();

    public virtual ICollection<SIRE_RegistroEliminado> SIRE_RegistroEliminado { get; set; } = new List<SIRE_RegistroEliminado>();
}
