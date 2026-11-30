using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class Migracion_ColumnaDTO
{
    public int iCveColumna { get; set; }

    public int iCveTabla { get; set; }

    public string cColumnaOrigen { get; set; } = null!;

    public string cColumnaDestino { get; set; } = null!;

    public string? cTipoTransformacion { get; set; }

    public string? cExpresion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual Migracion_TablaDTO iCveTablaNavigation { get; set; } = null!;
}
