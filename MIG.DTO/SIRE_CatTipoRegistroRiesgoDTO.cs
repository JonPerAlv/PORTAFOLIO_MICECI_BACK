using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_CatTipoRegistroRiesgoDTO
{
    public int iCveTipoRegistroRiesgo { get; set; }

    public string? cDescTipoRegistroRiesgo { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_RegistroFirmaDTO> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirmaDTO>();

    public virtual ICollection<SIRE_RegistroFirmaEliminadosDTO> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminadosDTO>();
}
