using Microsoft.EntityFrameworkCore;
using MIG.DAL.DBContext;
using MIG.DAL.Repositorios.Contrato;
using System.Linq.Expressions;

namespace MIG.DAL.Repositorios
{
    public class GenericRepository<TModelo> : IGenericRepository<TModelo> where TModelo : class
    {
        private readonly MICECIContext _dbContext;

        public GenericRepository(MICECIContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TModelo> Obtener(Expression<Func<TModelo, bool>> filtro)
        {
            try
            {
                TModelo modelo = await _dbContext.Set<TModelo>().FirstOrDefaultAsync(filtro);

                return modelo;
            }
            catch
            {
                throw;
            }
        }

        public async Task<TModelo> Crear(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Add(modelo);
                await _dbContext.SaveChangesAsync();

                return modelo;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Update(modelo);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> DeleteLogico(TModelo modelo)
        {
            try
            {
                // Buscar la propiedad bActivo mediante reflexión
                var propiedad = typeof(TModelo).GetProperty("bActivo");

                if (propiedad != null && propiedad.PropertyType == typeof(bool))
                {
                    // Establecer bActivo = false
                    propiedad.SetValue(modelo, false);
                }
                else if (propiedad != null && propiedad.PropertyType == typeof(bool?))
                {
                    // Para bool nullable
                    propiedad.SetValue(modelo, false);
                }

                _dbContext.Set<TModelo>().Update(modelo);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(TModelo modelo)
        {
            try
            {
                _dbContext.Set<TModelo>().Remove(modelo);
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<IQueryable<TModelo>> Consultar(Expression<Func<TModelo, bool>> filtro = null)
        {
            try
            {
                IQueryable<TModelo> queryModelo = filtro == null 
                    ? _dbContext.Set<TModelo>().AsNoTracking() 
                    : _dbContext.Set<TModelo>().AsNoTracking().Where(filtro);

                return queryModelo;
            }
            catch
            {
                throw;
            }
        }
    }
}