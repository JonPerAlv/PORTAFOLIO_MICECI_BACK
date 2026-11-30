using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_SIMS_ListaEventosDTO
{
    public int? iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCveSIMS_General { get; set; }

    public DateTime? dFechaSimulacro { get; set; }

    public int? iCveSIMS_CatHipotesisPlanteada { get; set; }

    public string? cDescripcionHipotesisPlanteada { get; set; }

    public int? iCveSIMS_CatTipoEvacuacion { get; set; }

    public string? cDescripcionTipoEvacuacion { get; set; }

    public int? iCveSIMS_CatTipoParticipacion { get; set; }

    public string? cDescripcionTipoParticipacion { get; set; }

    public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }

    public string? cDescripcionMotivoSinSimulacro { get; set; }

    public string? cObservacionGeneral { get; set; }

    public string? cOtraHipotesisPlanteada { get; set; }

    public string? cDuracionTotal { get; set; }

    public string? cHoraInicio { get; set; }

    public string? cHoraTermino { get; set; }

    public string? cTiempoEvacuacion { get; set; }

    public string? cOtroMotivoSinSimulacro { get; set; }

    public bool? bHoraSuenio { get; set; }

    public bool? bPresenciaPC { get; set; }
}
