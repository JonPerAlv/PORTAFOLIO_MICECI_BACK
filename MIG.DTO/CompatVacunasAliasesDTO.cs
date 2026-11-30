namespace MIG.DTO;

// Compatibility aliases for legacy DTO names used by services/controllers.
public class CatEnfermedadesDTO : VAC_CatEnfermedadesDTO { }
public class CatMotivosJustificacionesDTO : VAC_CatMotivosJustificacionesDTO { }
public class CatPeriodoInvernalDTO : VAC_CatPeriodoInvernalDTO { }
public class CatReactivoDTO : VAC_CatReactivoDTO { }
public class JustificacionNoVacunaDTO : VAC_JustificacionNoVacunaDTO { }
public class VacunaAplicadaDTO : VAC_VacunaAplicadaDTO { }

// public class sp_GetJustificacionesByPersonaDTO : VAC_sp_GetJustificacionesByPersonaDTO { }
// public class sp_GetVacunasByPersonaDTO : VAC_sp_GetVacunasByPersonaDTO { }
// public class sp_VerificarCumplimientoVacunacionCompletoDTO : VAC_sp_VerificarCumplimientoVacunacionCompletoDTO { }
// public class sp_VerificarCumplimientoVacunacionCompletoOOADDTO : VAC_sp_VerificarCumplimientoVacunacionCompletoOOADDTO { }
// public class sp_VerificarCumplimientoVacunacionCompletoOOAD_GuardDTO : VAC_sp_VerificarCumplimientoVacunacionCompletoOOAD_GuardDTO { }

public class FiltroCumplimientoDTO
{
    public string? cCveDelegacion { get; set; }
    public string? cCURP { get; set; }
    public int? iCveUnica { get; set; }
    public int iAnio { get; set; }
}
