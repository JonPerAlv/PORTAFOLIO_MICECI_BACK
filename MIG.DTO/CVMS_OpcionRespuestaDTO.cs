using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_OpcionRespuestaDTO
{
    public int iCveOpcionRespuesta { get; set; }

    public int iCveCatTipoRespuesta { get; set; }

    public string cDescRespuesta { get; set; } = null!;

    public int iValorPonderacion { get; set; }

    public int iOrden { get; set; }

    public bool? bActiva { get; set; }
}
