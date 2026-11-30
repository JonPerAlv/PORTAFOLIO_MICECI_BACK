using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class Migracion_Tabla
{
    public int iCveTabla { get; set; }

    public int iCveSistema { get; set; }

    public string cTablaOrigen { get; set; } = null!;

    public string cTablaDestino { get; set; } = null!;

    public int iOrdenMigracion { get; set; }

    public string cColumnaPK { get; set; } = null!;

    public string? cCondicion { get; set; }

    public string? cPreMigracion { get; set; }

    public string? cPostMigracion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<Migracion_Columna> Migracion_Columna { get; set; } = new List<Migracion_Columna>();

    public virtual Migracion_Sistema iCveSistemaNavigation { get; set; } = null!;
}
