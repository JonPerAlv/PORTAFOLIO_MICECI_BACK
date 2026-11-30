using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_Ejecucion
{
    public int? iCveSIMS_Ejecucion { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatHipotesisPlanteada { get; set; }

    public int? iCveSIMS_CatTipoEvacuacion { get; set; }

    public int? iCveSIMS_CatTipoParticipacion { get; set; }

    public string? cOtraHipotesisPlanteada { get; set; }

    public string? cOtraInstitucionApoyo { get; set; }

    public string? cDuracionTotal { get; set; }

    public string? cHoraInicio { get; set; }

    public string? cHoraTermino { get; set; }

    public string? cTiempoEvacuacion { get; set; }

    public bool? bEquipoIdentificacion { get; set; }

    public bool? bPrevioAviso { get; set; }

    public bool? bReunionEvacuacion { get; set; }

    public bool? bHoraSuenio { get; set; }

    public bool? bPresenciaPC { get; set; }

    public string? cBrigadaEspecial { get; set; }

    public string? cObservacionGeneral { get; set; }

    public string? cOtroEquipoUtilizado { get; set; }

    public string? cOtroSIAlertamiento { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual SIMS_CatHipotesisPlanteada? iCveSIMS_CatHipotesisPlanteadaNavigation { get; set; }

    public virtual SIMS_CatTipoEvacuacion? iCveSIMS_CatTipoEvacuacionNavigation { get; set; }

    public virtual SIMS_CatTipoParticipacion? iCveSIMS_CatTipoParticipacionNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
