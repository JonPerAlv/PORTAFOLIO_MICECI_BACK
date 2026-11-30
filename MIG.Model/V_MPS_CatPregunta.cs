using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class V_MPS_CatPregunta
{
    public int iCveRegistroPregunta { get; set; }

    public int iCveSeccion { get; set; }

    public string? cSeccionNumeral { get; set; }

    public string? cSeccionTitulo { get; set; }

    public string cPregunta { get; set; } = null!;

    public string? cNota1 { get; set; }

    public string? cNota2 { get; set; }

    public string? iNumeral { get; set; }

    public bool? bActiva { get; set; }
}
