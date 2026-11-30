using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_RAU_ListaSeguimientosDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public DateTime dFechaSeguimiento { get; set; }

    public int iCveProfesionalSalud { get; set; }

    public string? cDescripcion { get; set; }

    public string? cDetalleEspecialistaOtro { get; set; }

    public string? cDiagnostico { get; set; }
}
