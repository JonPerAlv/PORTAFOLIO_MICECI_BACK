using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatPreguntaActivas
{
    public int iCvePreguntaActiva { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int iAnio { get; set; }

    public int iSemestre { get; set; }

    public virtual CVMS_CatPregunta iCveRegistroPreguntaNavigation { get; set; } = null!;
}
