using MIG.DTO;
namespace MIG.DAL.Repositorios.Contrato;
public interface IDashboardRepository
{
    Task<BRDashboardDTO> BR(DashboardFiltroDTO filtro);
    Task<SIMSDashboardDTO> SIMS(DashboardFiltroDTO filtro);
    Task<SIREDashboardDTO> SIRE(DashboardFiltroDTO filtro);
    Task<VACDashboardDTO> VAC(DashboardFiltroDTO filtro);
}
