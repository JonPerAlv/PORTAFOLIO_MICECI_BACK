using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VSPMPSDatosGuardarDTO
{
    public MPS_VisitaGuarderiaDTO Cuestionario { get; set; }
    public List<MPS_RespuestasDTO> Respuestas { get; set; }
    public bool bEnvioManual { get; set; }
}
