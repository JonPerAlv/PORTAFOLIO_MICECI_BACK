using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatPreguntaDTO
{
    public int iCveRegistroPregunta { get; set; }

    public int? iCveSubSeccionGeneral { get; set; }

    public int? iNumeral { get; set; }

    public string cPregunta { get; set; } = null!;

    public bool? bActiva { get; set; }

    public virtual ICollection<CVMS_VersionPreguntaDTO> CVMS_VersionPregunta { get; set; } = new List<CVMS_VersionPreguntaDTO>();

    public virtual CVMS_CatSubSeccionDTO? iCveSubSeccionGeneralNavigation { get; set; }
}
