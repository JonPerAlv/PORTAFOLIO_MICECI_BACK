using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatParticipantesAutoridadesDTO
{
    public int iCveSIMS_CatParticipantesAutoridades { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionParticipantesAutoridadesDTO> SIMS_EjecucionParticipantesAutoridades { get; set; } = new List<SIMS_EjecucionParticipantesAutoridadesDTO>();
}
