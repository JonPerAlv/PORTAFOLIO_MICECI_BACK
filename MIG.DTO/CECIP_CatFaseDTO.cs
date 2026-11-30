using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatFaseDTO
{
    public int iCveFase { get; set; }

    public string cDescripcion { get; set; } = null!;

    public string? cColor { get; set; }

    public int iOrden { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<CECIP_CatSeccionDTO> CECIP_CatSeccion { get; set; } = new List<CECIP_CatSeccionDTO>();

    public virtual ICollection<CECIP_RelEstatusFaseDTO> CECIP_RelEstatusFase { get; set; } = new List<CECIP_RelEstatusFaseDTO>();
}
