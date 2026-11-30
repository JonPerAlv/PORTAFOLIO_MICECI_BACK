using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_CatPregunta
{
    public int iCveRegistroPregunta { get; set; }

    public int iCveSeccion { get; set; }

    public string cPregunta { get; set; } = null!;

    public string? cNota1 { get; set; }

    public string? cNota2 { get; set; }

    public string? iNumeral { get; set; }

    public bool? bActiva { get; set; }

    public string? cPreguntaCorta { get; set; }

    public virtual ICollection<MPS_CatPreguntaActivas> MPS_CatPreguntaActivas { get; set; } = new List<MPS_CatPreguntaActivas>();

    public virtual ICollection<MPS_CatTipoRespuestaActivas> MPS_CatTipoRespuestaActivas { get; set; } = new List<MPS_CatTipoRespuestaActivas>();

    public virtual ICollection<MPS_Respuestas> MPS_Respuestas { get; set; } = new List<MPS_Respuestas>();

    public virtual MPS_CatSeccion iCveSeccionNavigation { get; set; } = null!;
}
