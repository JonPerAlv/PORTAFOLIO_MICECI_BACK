using System;
using System.Threading.Tasks;
using MIG.DTO;
using MIG.Utility;
using Serilog;

namespace MIG.API.Helpers
{
    public static class ResponseHelper
    {
        public static async Task<Response<T>> WrapAsync<T>(Func<Task<T>> serviceCall, string context, object inputData = null, string successMsg = null)
        {
            var rsp = new Response<T>();
            try
            {
                rsp.status = true;
                rsp.msg = !string.IsNullOrWhiteSpace(successMsg) ? successMsg : $"{context} Exitoso";
                rsp.value = await serviceCall();
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
                
                // Registro estructurado asíncrono en disco de la excepción y los parámetros del cliente
                Log.Error(ex, "Excepción en el endpoint {Contexto} | Parámetros: {@InputData}", context, inputData);
            }
            return rsp;
        }
    }
}
