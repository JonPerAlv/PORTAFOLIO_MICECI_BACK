using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EvaluacionGeneralDTO
{
    public int iCveSIMS_EvaluacionGeneral { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatCalificacionEvaluacionGeneral { get; set; }

    public int? iCveSIMS_CatEvaluacionGeneral { get; set; }

    public virtual SIMS_CatCalificacionEvaluacionGeneralDTO? iCveSIMS_CatCalificacionEvaluacionGeneralNavigation { get; set; }

    public virtual SIMS_CatEvaluacionGeneralDTO? iCveSIMS_CatEvaluacionGeneralNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
