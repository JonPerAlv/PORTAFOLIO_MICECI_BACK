using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class V_RAU_ListaSeguimientos
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public DateTime dFechaSeguimiento { get; set; }

    public int iCveProfesionalSalud { get; set; }

    public string? cDescripcion { get; set; }

    public string? cDetalleEspecialistaOtro { get; set; }

    public string? cDiagnostico { get; set; }
}
