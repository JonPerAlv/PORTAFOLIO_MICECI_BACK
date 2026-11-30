using System;

namespace MIG.Model;

public partial class MIG_ConfiguracionGeneral
{
    public int iCveConfiguracion { get; set; }
    public string cClaveConfiguracion { get; set; } = null!;
    public string? cValorConfiguracion { get; set; }
    public string? cDescripcion { get; set; }
    public bool bActivo { get; set; }
    public DateTime dFechaUltimaActualizacion { get; set; }
}
