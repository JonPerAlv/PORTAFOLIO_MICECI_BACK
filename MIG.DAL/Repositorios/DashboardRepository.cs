using Dapper;
using System.Data;
using MIG.DTO;
using MIG.DAL.Repositorios.Contrato;
namespace MIG.DAL.Repositorios;
public sealed class DashboardRepository(IDbConnection connection) : IDashboardRepository
{
    private async Task<T> Resumen<T>(string procedure, DashboardFiltroDTO filtro) =>
        await connection.QuerySingleAsync<T>(procedure, new {
            cCveDelegacion = string.IsNullOrWhiteSpace(filtro.cCveDelegacion) || filtro.cCveDelegacion == "09" ? null : filtro.cCveDelegacion,
            iCveUnica = filtro.iCveUnica > 0 ? filtro.iCveUnica : null,
            filtro.iAnio, filtro.iMes
        }, commandType: CommandType.StoredProcedure);
    public Task<BRDashboardDTO> BR(DashboardFiltroDTO filtro) => Resumen<BRDashboardDTO>("BR_Dashboard_Resumen", filtro);
    public Task<SIMSDashboardDTO> SIMS(DashboardFiltroDTO filtro) => Resumen<SIMSDashboardDTO>("SIMS_Dashboard_Resumen", filtro);
    public Task<SIREDashboardDTO> SIRE(DashboardFiltroDTO filtro) => Resumen<SIREDashboardDTO>("SIRE_Dashboard_Resumen", filtro);
    public Task<VACDashboardDTO> VAC(DashboardFiltroDTO filtro) => Resumen<VACDashboardDTO>("VAC_Dashboard_Resumen", filtro);
}
