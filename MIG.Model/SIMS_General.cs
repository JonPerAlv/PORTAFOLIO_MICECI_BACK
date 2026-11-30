using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_General
{
    public int iCveSIMS_General { get; set; }

    public int? iCveUnica { get; set; }

    public int? iPoblacionFija { get; set; }

    public int? iPoblacionFlotante { get; set; }

    public int? iNiveles { get; set; }

    public string? cOtrosParticipantesAutoridades { get; set; }

    public bool? bElevadores { get; set; }

    public bool? bEscalerasdeEmergencia { get; set; }

    public bool? bEstacionamiento { get; set; }

    public bool? bHelipuerto { get; set; }

    public bool? bSalidasdeEmergencia { get; set; }

    public bool? bRampasdeEmergencia { get; set; }

    public DateTime? dFechaSimulacro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public bool? bSimulacro5Junio { get; set; }

    public bool? bSimulacroAnual1985 { get; set; }


    public virtual ICollection<SIMS_DatosSimulacro> SIMS_DatosSimulacro { get; set; } = new List<SIMS_DatosSimulacro>();

    public virtual ICollection<SIMS_DatosSimulacroGabinete> SIMS_DatosSimulacroGabinete { get; set; } = new List<SIMS_DatosSimulacroGabinete>();

    public virtual ICollection<SIMS_Ejecucion> SIMS_Ejecucion { get; set; } = new List<SIMS_Ejecucion>();

    public virtual ICollection<SIMS_EjecucionBrigadasParticiparon> SIMS_EjecucionBrigadasParticiparon { get; set; } = new List<SIMS_EjecucionBrigadasParticiparon>();

    public virtual ICollection<SIMS_EjecucionEquipoInstalado_Senalizado> SIMS_EjecucionEquipoInstalado_Senalizado { get; set; } = new List<SIMS_EjecucionEquipoInstalado_Senalizado>();

    public virtual ICollection<SIMS_EjecucionEquipoUsado> SIMS_EjecucionEquipoUsado { get; set; } = new List<SIMS_EjecucionEquipoUsado>();

    public virtual ICollection<SIMS_EjecucionInstitucionApoyo> SIMS_EjecucionInstitucionApoyo { get; set; } = new List<SIMS_EjecucionInstitucionApoyo>();

    public virtual ICollection<SIMS_EjecucionParticipantesAutoridades> SIMS_EjecucionParticipantesAutoridades { get; set; } = new List<SIMS_EjecucionParticipantesAutoridades>();

    public virtual ICollection<SIMS_EjecucionPersonalEvacuado> SIMS_EjecucionPersonalEvacuado { get; set; } = new List<SIMS_EjecucionPersonalEvacuado>();

    public virtual ICollection<SIMS_EjecucionSIAlertamiento> SIMS_EjecucionSIAlertamiento { get; set; } = new List<SIMS_EjecucionSIAlertamiento>();

    public virtual ICollection<SIMS_EvaluacionGeneral> SIMS_EvaluacionGeneral { get; set; } = new List<SIMS_EvaluacionGeneral>();

    public virtual Unidades? iCveUnicaNavigation { get; set; }
}
