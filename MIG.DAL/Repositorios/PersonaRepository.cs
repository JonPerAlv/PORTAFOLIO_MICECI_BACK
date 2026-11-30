using Dapper;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly IDbConnection _dbConnection;

        public PersonaRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<bool> PersonalUnidades_Registro(PersonalUnidades_Registro_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@iCveUnica", item.iCveUnica, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveRegistroPersona", item.iCveRegistroPersona, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@iCveCatEstatusPersonal", item.iCveCatEstatusPersonal, DbType.Int32, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("PersonalUnidades_Registro", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

        public async Task<bool> Persona_Registro(Persona_Registro_DTO item)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_cCURP", item.p_cCURP, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cNombre", item.p_cNombre, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cPrimerApellido", item.p_cPrimerApellido, DbType.String, ParameterDirection.Input);
            parameters.Add("@p_cSegundoApellido", item.p_cSegundoApellido, DbType.String, ParameterDirection.Input);
            await _dbConnection.ExecuteAsync("Persona_Registro", parameters, commandType: CommandType.StoredProcedure);
            return true;
        }

    }
}
