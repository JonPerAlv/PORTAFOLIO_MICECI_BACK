using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIG.Model;

[Table("MIG_AvisoPrivacidadFirma")]
public partial class MIG_AvisoPrivacidadFirma
{
    [Key]
    public int iCveFirmaAviso { get; set; }
    public int? iCveUnica { get; set; }
    public int iCveUsuario { get; set; }
    public string cNombreDirectora { get; set; } = null!;
    public string cCurpDirectora { get; set; } = null!;
    public string cVersionAviso { get; set; } = "1.0";
    public DateTime dFechaFirma { get; set; }
    public string cHashSelloDigital { get; set; } = null!;
    public bool bVigente { get; set; } = true;
    public DateTime? dFechaRelevo { get; set; }
    public int? iCveUsuarioRelevo { get; set; }
    public string? cObservaciones { get; set; }
}
