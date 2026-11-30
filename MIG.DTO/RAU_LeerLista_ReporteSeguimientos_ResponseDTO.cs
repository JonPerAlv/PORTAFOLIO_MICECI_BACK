using System;

namespace MIG.DTO;

public partial class RAU_LeerLista_ReporteSeguimientos_ResponseDTO
{
    public int iCveRegistro { get; set; }
    public int iCveRAUNotificacion { get; set; }
    public DateTime? dFechaSeguimiento { get; set; }
    public int? iCveProfesionalSalud { get; set; }
    public string? cDescripcion { get; set; }
    public string? cDetalleEspecialistaOtro { get; set; }
    public string? cDiagnostico { get; set; }
    public DateTime? dFechaRegistro { get; set; }
}
