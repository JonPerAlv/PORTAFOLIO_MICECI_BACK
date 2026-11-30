using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatDonTipoDonanteDTO
{
    public int iCveDonTipoDonante { get; set; }

    public string? cDescDonTipoDonante { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_PreguntaTipoDonanteDTO> CECIP_PreguntaTipoDonante { get; set; } = new List<CECIP_PreguntaTipoDonanteDTO>();

    public virtual ICollection<CECIP_ProyectoDTO> CECIP_Proyecto { get; set; } = new List<CECIP_ProyectoDTO>();
}
