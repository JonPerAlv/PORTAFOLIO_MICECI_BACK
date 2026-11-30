using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_Dashboard_KPIsDTO
{
    public int? iTotalUnidadesActivas { get; set; }

    public int? iTotalEventosRAUAnio { get; set; }

    public int? iTotalEventosRAUAbiertos { get; set; }

    public int? iTotalBrotesActivos { get; set; }

    public int? iTotalSimulacrosAnio { get; set; }

    public int? iTotalRiesgoAltoActivo { get; set; }

    public int? iTotalVisitasProgramadas { get; set; }

    public int? iTotalVisitasRealizadas { get; set; }

    public int? iTotalVacunasAnio { get; set; }

    public int? iTotalProyectosCECIP { get; set; }

    public DateTime dFechaConsulta { get; set; }
}
