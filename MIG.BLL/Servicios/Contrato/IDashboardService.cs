using MIG.DTO;
namespace MIG.BLL.Servicios.Contrato;
public interface IDashboardService
{
    Task<BRDashboardDTO> BR(DashboardFiltroDTO filtro);
    Task<SIMSDashboardDTO> SIMS(DashboardFiltroDTO filtro);
    Task<SIREDashboardDTO> SIRE(DashboardFiltroDTO filtro);
    Task<VACDashboardDTO> VAC(DashboardFiltroDTO filtro);
}
