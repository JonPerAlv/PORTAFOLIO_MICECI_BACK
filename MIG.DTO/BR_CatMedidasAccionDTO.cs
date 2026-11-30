using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatMedidasAccionDTO
{
    public int iCveMedidasAccion { get; set; }

    public int? iTipoMedida { get; set; }

    public string? cDescMedidasAccion { get; set; }

    public string? cAbreviatura { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CatMedidasInstruccionesDTO> BR_CatMedidasInstrucciones { get; set; } = new List<BR_CatMedidasInstruccionesDTO>();

    public virtual ICollection<BR_MedidasIdentificadasMEDTO> BR_MedidasIdentificadasME { get; set; } = new List<BR_MedidasIdentificadasMEDTO>();

    public virtual ICollection<BR_MedidasIdentificadasMGDTO> BR_MedidasIdentificadasMG { get; set; } = new List<BR_MedidasIdentificadasMGDTO>();
}
