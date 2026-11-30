using System;

namespace MIG.DTO;

public partial class RAU_LeerLista_ReporteCierreComplicacion_ResponseDTO
{
    public int iCveRegistro { get; set; }
    public int iCveRAUNotificacion { get; set; }
    public int iCveComplicacion { get; set; }
    public string? cDetalleOtro { get; set; }
    public string? cDictamenCausaFallecimiento { get; set; }
    public string? cDictamenDenuncia { get; set; }
    public string? cFolioMO { get; set; }
    public string? cDenunciaDependencia { get; set; }
    public string? cDenunciaPersona { get; set; }
    public DateTime? dFechaDefuncion { get; set; }
    public DateTime? dFechaDenuncia { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }
}
