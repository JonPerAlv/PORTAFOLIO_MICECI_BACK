using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatParticipantesAutoridades
{
    public int iCveSIMS_CatParticipantesAutoridades { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionParticipantesAutoridades> SIMS_EjecucionParticipantesAutoridades { get; set; } = new List<SIMS_EjecucionParticipantesAutoridades>();
}
