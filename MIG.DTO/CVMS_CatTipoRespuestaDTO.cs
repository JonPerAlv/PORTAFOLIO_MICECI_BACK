using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatTipoRespuestaDTO
{
    public int iCveCatTipoRespuesta { get; set; }

    public string? cDescTipoRespuesta { get; set; }

    public bool? bActiva { get; set; }

    public virtual ICollection<CVMS_VersionPreguntaDTO> CVMS_VersionPregunta { get; set; } = new List<CVMS_VersionPreguntaDTO>();
}
