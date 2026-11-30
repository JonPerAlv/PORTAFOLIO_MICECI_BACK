using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EvaluacionGeneral
{
    public int? iCveSIMS_EvaluacionGeneral { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatCalificacionEvaluacionGeneral { get; set; }

    public int? iCveSIMS_CatEvaluacionGeneral { get; set; }

    public virtual SIMS_CatCalificacionEvaluacionGeneral? iCveSIMS_CatCalificacionEvaluacionGeneralNavigation { get; set; }

    public virtual SIMS_CatEvaluacionGeneral? iCveSIMS_CatEvaluacionGeneralNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
