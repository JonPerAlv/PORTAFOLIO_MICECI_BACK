using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionParticipantesAutoridadesDTO
{
    public int iCveSIMS_EjecucionParticipantesAutoridades { get; set; }

    public int? iCveSIMS_CatParticipantesAutoridades { get; set; }

    public int? iCveSIMS_General { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatParticipantesAutoridadesDTO? iCveSIMS_CatParticipantesAutoridadesNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
