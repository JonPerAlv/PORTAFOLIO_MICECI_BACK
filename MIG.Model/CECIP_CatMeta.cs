using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatMeta
{
    public int iCveMeta { get; set; }

    public string? cEFE_KEY { get; set; }

    public int? iTotal { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public string? cMUN_KEY { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_CatMetaAnual> CECIP_CatMetaAnual { get; set; } = new List<CECIP_CatMetaAnual>();
}
