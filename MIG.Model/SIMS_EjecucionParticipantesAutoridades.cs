using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionParticipantesAutoridades
{
    public int? iCveSIMS_EjecucionParticipantesAutoridades { get; set; }

    public int? iCveSIMS_CatParticipantesAutoridades { get; set; }

    public int? iCveSIMS_General { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatParticipantesAutoridades? iCveSIMS_CatParticipantesAutoridadesNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
