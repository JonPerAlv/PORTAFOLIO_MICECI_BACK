using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_CatEstatusRegistroDTO
{
    public int iCveEstatus { get; set; }

    public string? cDescLocal { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_RegistroDTO> SIRE_Registro { get; set; } = new List<SIRE_RegistroDTO>();

    public virtual ICollection<SIRE_RegistroEliminadoDTO> SIRE_RegistroEliminado { get; set; } = new List<SIRE_RegistroEliminadoDTO>();

    public virtual ICollection<SIRE_RegistroFirmaDTO> SIRE_RegistroFirma { get; set; } = new List<SIRE_RegistroFirmaDTO>();

    public virtual ICollection<SIRE_RegistroFirmaEliminadosDTO> SIRE_RegistroFirmaEliminados { get; set; } = new List<SIRE_RegistroFirmaEliminadosDTO>();

    public virtual ICollection<SIRE_RegistroGeneralDTO> SIRE_RegistroGeneral { get; set; } = new List<SIRE_RegistroGeneralDTO>();
}
