using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VW_MIG_RolesPermisos
{
    public int iCveRol { get; set; }

    public string cDescRol { get; set; } = null!;

    public int iCvePagina { get; set; }

    public string? cRuta { get; set; }

    public string? cTextoMenu { get; set; }

    public bool? bVisibleEnMenu { get; set; }

    public int? iOrden { get; set; }

    public string? cDescHerramienta { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }

      public int? iNumNotificacionMenu { get; set; }
    public int? iNumNotificacion { get; set; }
}
