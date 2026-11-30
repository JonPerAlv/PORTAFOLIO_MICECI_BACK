using MIG.DTO;
using MIG.DAL.Repositorios.Contrato;
using MIG.BLL.Servicios.Contrato;
namespace MIG.BLL.Servicios;
public sealed class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public Task<BRDashboardDTO> BR(DashboardFiltroDTO filtro) => repository.BR(filtro);
    public Task<SIMSDashboardDTO> SIMS(DashboardFiltroDTO filtro) => repository.SIMS(filtro);
    public Task<SIREDashboardDTO> SIRE(DashboardFiltroDTO filtro) => repository.SIRE(filtro);
    public Task<VACDashboardDTO> VAC(DashboardFiltroDTO filtro) => repository.VAC(filtro);
}
