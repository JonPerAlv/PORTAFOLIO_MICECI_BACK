using Dapper;
using MIG.DTO;
using System.Data;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IConfiguracionRepository
    {
        Task<MIG_ConfiguracionGeneralDTO?> ObtenerPorClave(string clave);
        Task<bool> Actualizar(string clave, string valor, bool activo);
    }
}
