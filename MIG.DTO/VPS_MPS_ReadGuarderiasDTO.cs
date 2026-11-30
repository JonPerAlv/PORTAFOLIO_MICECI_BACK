namespace MIG.DTO;

public partial class VSP_MPS_ReadGuarderiasDTO
{
    public int? iCveUnica { get; set; }
    public string? cCveDelegacion { get; set; }
    public string? cDelegacion { get; set; }
    public string? cLocalidad { get; set; }
    public string? cCveEsquema { get; set; }
    public string? cCveNumeroUnidad { get; set; }
    public string? cNombreGuarderia { get; set; }
    public DateTime? dFechaProgramacion { get; set; }
    public DateTime? dFechaProgramacionInicial { get; set; }
    public DateTime? dFechaUltimaReprogramacion { get; set; }
    public bool? bReprogramada { get; set; }
    public int? iAnio{ get; set; }
    public int? iMes { get; set; }
    public int? iCveVisita { get; set; }
    public int? iCveEstatusVisita { get; set; }
    public string? cDescEstatusVisita { get; set; }
    public DateTime? dFechaRealizada { get; set; }
    public bool? bUltimoRegistro { get; set; }
    public string? cDescMotivoMovimiento { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }
    public int? iCveRegistro { get; set; }


}