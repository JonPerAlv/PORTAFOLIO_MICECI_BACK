using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_GeneralDTO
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


    public virtual ICollection<SIMS_DatosSimulacroDTO> SIMS_DatosSimulacro { get; set; } = new List<SIMS_DatosSimulacroDTO>();

    public virtual ICollection<SIMS_DatosSimulacroGabineteDTO> SIMS_DatosSimulacroGabinete { get; set; } = new List<SIMS_DatosSimulacroGabineteDTO>();

    public virtual ICollection<SIMS_EjecucionDTO> SIMS_Ejecucion { get; set; } = new List<SIMS_EjecucionDTO>();

    public virtual ICollection<SIMS_EjecucionBrigadasParticiparonDTO> SIMS_EjecucionBrigadasParticiparon { get; set; } = new List<SIMS_EjecucionBrigadasParticiparonDTO>();

    public virtual ICollection<SIMS_EjecucionEquipoInstalado_SenalizadoDTO> SIMS_EjecucionEquipoInstalado_Senalizado { get; set; } = new List<SIMS_EjecucionEquipoInstalado_SenalizadoDTO>();

    public virtual ICollection<SIMS_EjecucionEquipoUsadoDTO> SIMS_EjecucionEquipoUsado { get; set; } = new List<SIMS_EjecucionEquipoUsadoDTO>();

    public virtual ICollection<SIMS_EjecucionInstitucionApoyoDTO> SIMS_EjecucionInstitucionApoyo { get; set; } = new List<SIMS_EjecucionInstitucionApoyoDTO>();

    public virtual ICollection<SIMS_EjecucionParticipantesAutoridadesDTO> SIMS_EjecucionParticipantesAutoridades { get; set; } = new List<SIMS_EjecucionParticipantesAutoridadesDTO>();

    public virtual ICollection<SIMS_EjecucionPersonalEvacuadoDTO> SIMS_EjecucionPersonalEvacuado { get; set; } = new List<SIMS_EjecucionPersonalEvacuadoDTO>();

    public virtual ICollection<SIMS_EjecucionSIAlertamientoDTO> SIMS_EjecucionSIAlertamiento { get; set; } = new List<SIMS_EjecucionSIAlertamientoDTO>();

    public virtual ICollection<SIMS_EvaluacionGeneralDTO> SIMS_EvaluacionGeneral { get; set; } = new List<SIMS_EvaluacionGeneralDTO>();

    public virtual UnidadesDTO? iCveUnicaNavigation { get; set; }
}
