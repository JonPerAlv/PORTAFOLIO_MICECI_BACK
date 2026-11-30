using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatMetaAnualDTO
{
    public int iCveCatMetaAnual { get; set; }

    public int iAnio { get; set; }

    public int? iTotal { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_CatMetaDTO iCveCatMetaAnualNavigation { get; set; } = null!;
}
