using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_CatPeriodosProgramacionDTO
{
    public int iCveCatPeriodosProgramacion { get; set; }

    public DateTime? dFechaInicio { get; set; }

    public DateTime? dFechaFin { get; set; }

    public DateTime? dFechaExtension { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_RegistroFirmaDTO> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirmaDTO>();

    public virtual ICollection<SIRE_RegistroFirmaEliminadosDTO> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminadosDTO>();
}
