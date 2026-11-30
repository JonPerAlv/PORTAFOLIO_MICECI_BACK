using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatMedidasAccion
{
    public int iCveMedidasAccion { get; set; }

    public int? iTipoMedida { get; set; }

    public string? cDescMedidasAccion { get; set; }

    public string? cAbreviatura { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CatMedidasInstrucciones> BR_CatMedidasInstrucciones { get; set; } = new List<BR_CatMedidasInstrucciones>();

    public virtual ICollection<BR_MedidasIdentificadasME> BR_MedidasIdentificadasME { get; set; } = new List<BR_MedidasIdentificadasME>();

    public virtual ICollection<BR_MedidasIdentificadasMG> BR_MedidasIdentificadasMG { get; set; } = new List<BR_MedidasIdentificadasMG>();
}
