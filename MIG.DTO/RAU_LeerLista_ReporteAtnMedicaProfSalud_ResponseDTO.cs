using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_LeerLista_ReporteAtnMedicaProfSalud_ResponseDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int? iCveProfesionalSalud { get; set; }
    public int? iPrioridad { get; set; }
    public string? cDetalleEspecialistaOtro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }


}
