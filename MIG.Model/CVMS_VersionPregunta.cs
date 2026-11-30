using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_VersionPregunta
{
    public int iCveVersionPregunta { get; set; }

    public int iCveVersion { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int iCveSubSeccionGeneral { get; set; }

    public int? iNumeral { get; set; }

    public int iCveCatTipoRespuesta { get; set; }

    public int iOrden { get; set; }

    public bool? bObligatoria { get; set; }

    public bool? bActiva { get; set; }

    public virtual CVMS_CatTipoRespuesta iCveCatTipoRespuestaNavigation { get; set; } = null!;

    public virtual CVMS_CatPregunta iCveRegistroPreguntaNavigation { get; set; } = null!;

    public virtual CVMS_CatSubSeccion iCveSubSeccionGeneralNavigation { get; set; } = null!;
}
