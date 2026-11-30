using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class Migracion_Sistema
{
    public int iCveSistema { get; set; }

    public string cSistema { get; set; } = null!;

    public string? cDescripcion { get; set; }

    public string cServidorOrigen { get; set; } = null!;

    public string cBaseOrigen { get; set; } = null!;

    public bool? bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<Migracion_Tabla> Migracion_Tabla { get; set; } = new List<Migracion_Tabla>();
}
