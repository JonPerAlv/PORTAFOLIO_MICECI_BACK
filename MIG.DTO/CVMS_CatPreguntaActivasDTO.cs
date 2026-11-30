using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatPreguntaActivasDTO
{
    public int iCvePreguntaActiva { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int iAnio { get; set; }

    public int iSemestre { get; set; }

    public virtual CVMS_CatPreguntaDTO iCveRegistroPreguntaNavigation { get; set; } = null!;
}
