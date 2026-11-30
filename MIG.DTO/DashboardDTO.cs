using System.ComponentModel.DataAnnotations;
namespace MIG.DTO;
public sealed class DashboardFiltroDTO
{
    [StringLength(2)] public string? cCveDelegacion { get; set; }
    public int? iCveUnica { get; set; }
    [Range(1900, 9998)] public int? iAnio { get; set; }
    [Range(1, 12)] public int? iMes { get; set; }
}
public sealed class BRDashboardDTO
{
    public int iAlarmaActivos { get; set; }
    public int iAlarmaRevisionOOAD { get; set; }
    public int iAlarmaObservacionesOOAD { get; set; }
    public int iAlarmaRevisionNC { get; set; }
    public int iAlarmaObservacionesNC { get; set; }
    public int iAlarmaCierreSolicitado { get; set; }
    public int iAlarmaCierreAutorizado { get; set; }
    public int iAlarmaMas60 { get; set; }
}
public sealed class SIMSDashboardDTO
{
    public int iAlarmaIncompletosAnual { get; set; }
    public int iAlarmaIncompletosMensual { get; set; }
    public int iAlarmaIncompletosTrimestral { get; set; }
}
public sealed class SIREDashboardDTO
{
    public int iEnviadoSemestre1 { get; set; }
    public int iNoEnviadoSemestre1 { get; set; }
    public int iEnviadoSemestre2 { get; set; }
    public int iNoEnviadoSemestre2 { get; set; }
}
public sealed class VACDashboardDTO
{
    public int iTotalPersonalActivo { get; set; }
    public int iTotalPersonalVacunado1 { get; set; }
    public int iTotalPersonalVacunado2 { get; set; }
    public int iTotalPersonalVacunado3 { get; set; }
    public int iTotalPersonalVacunado4 { get; set; }
}
