using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MIG.DAL.DBContext;
using MIG.DAL.Repositorios.Contrato;
using MIG.DAL.Repositorios;
using MIG.BLL.Servicios.Contrato;
using MIG.BLL.Servicios;
using MIG.Utility;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MIG.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencias(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            
            services.AddDbContext<MICECIContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(AutoMapperProfile).Assembly));
            services.AddMemoryCache();
            services.AddSingleton<ICacheService, CacheService>();
            
            services.AddScoped<IDbConnection>(sp => new SqlConnection(connectionString));

            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            
            services.AddScoped<IBR_CatalogosService, BR_CatalogosService>();
            services.AddScoped<IBRRepository, BRRepository>();
            services.AddScoped<IDashboardRepository, DashboardRepository>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IBRService, BRService>();
            
            services.AddScoped<IVAC_CatalogosService, VAC_CatalogosService>();
            services.AddScoped<IVACRepository, VACRepository>();
            services.AddScoped<IVACService, VACService>();
            
            services.AddScoped<ISIMS_CatalogosService, SIMS_CatalogosService>();
            services.AddScoped<ISIMSRepository, SIMSRepository>();
            services.AddScoped<ISIMSService, SIMSService>();
            
            services.AddScoped<IRAU_CatalogosService, RAU_CatalogosService>();
            services.AddScoped<IRAURepository, RAURepository>();
            services.AddScoped<IRAUService, RAUService>();
            
            services.AddScoped<IMPS_CatalogosService, MPS_CatalogosService>();
            services.AddScoped<IMPSRepository, MPSRepository>();
            services.AddScoped<IMPSService, MPSService>();
            
            services.AddScoped<ICVMS_CatalogosService, CVMS_CatalogosService>();
            services.AddScoped<ICVMSRepository, CVMSRepository>();
            services.AddScoped<ICVMSService, CVMSService>();
            
            // CLIC (Check List de Interacciones de Calidad)
            services.AddScoped<ICLICRepository, CLICRepository>();
            services.AddScoped<ICLICService, CLICService>();
            services.AddScoped<ICLIC_CatalogosService, CLIC_CatalogosService>();
            
            services.AddScoped<ICECIP_CatalogosService, CECIP_CatalogosService>();
            services.AddScoped<ICECIPRepository, CECIPRepository>();
            services.AddScoped<ICECIPService, CECIPService>();
            
            services.AddScoped<ISIRE_CatalogosService, SIRE_CatalogosService>();
            services.AddScoped<ISIRERepository, SIRERepository>();
            services.AddScoped<ISIREService, SIREService>();
            
            services.AddScoped<IRUNRepository, RUNRepository>();
            services.AddScoped<IRUNService, RUNService>();
            
            services.AddScoped<IMIGRepository, MIGRepository>();
            services.AddScoped<IMIGService, MIGService>();
            
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            
            services.AddScoped<IPersonaRepository, PersonaRepository>();
            services.AddScoped<IPersonaService, PersonaService>();
            
            services.AddScoped<INinosRepository, NinosRepository>();
            services.AddScoped<INinosService, NinosService>();
            
            services.AddScoped<IUnidadesService, UnidadesService>();
            
            // GEN central services and repository
            services.AddScoped<IGENRepository, GENRepository>();
            services.AddScoped<IGENService, GENService>();

            // Notificaciones
            services.AddScoped<INotificacionRepository, NotificacionRepository>();
            services.AddScoped<INotificacionService, NotificacionService>();

            // Motor Universal de Reportes Dinámicos
            services.AddScoped<IReporteDinamicoRepository, ReporteDinamicoRepository>();
            services.AddScoped<IReporteDinamicoService, ReporteDinamicoService>();

            // SOP (Soporte Técnico SIAG / MIG)
            services.AddScoped<ISOPRepository, SOPRepository>();
            services.AddScoped<ISOPService, SOPService>();
        }
    }
}
