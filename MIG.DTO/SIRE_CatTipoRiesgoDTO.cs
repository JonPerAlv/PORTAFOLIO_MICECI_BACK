using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_CatTipoRiesgoDTO
{
    public int iCveCatTipoRiesgo { get; set; }

    public string? cDescTipoRiesgo { get; set; }

    public bool? bActivo { get; set; }

    public string? cImagen { get; set; }

    public virtual ICollection<SIRE_RegistroDTO> SIRE_Registro { get; set; } = new List<SIRE_RegistroDTO>();

    public virtual ICollection<SIRE_RegistroEliminadoDTO> SIRE_RegistroEliminado { get; set; } = new List<SIRE_RegistroEliminadoDTO>();
}
