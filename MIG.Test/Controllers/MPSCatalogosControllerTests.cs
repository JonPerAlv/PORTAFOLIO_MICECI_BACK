using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Controllers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.Test.Controllers
{
    public class MPSCatalogosControllerTests
    {
        [Fact]
        public async Task Leer_MPS_CatEstatusVisita_ReturnsOk()
        {
            // Arrange
            var mockSvc = new Mock<IMPS_CatalogosService>();
            mockSvc.Setup(s => s.Leer_MPS_CatEstatusVisita())
                   .ReturnsAsync(new List<MPS_CatEstatusVisitaDTO>
                   {
                       new MPS_CatEstatusVisitaDTO { iCveEstatusVisita = 1, cDescEstatusVisita = "Programada" }
                   });

            var controller = new MPS_CatalogosController(mockSvc.Object);

            // Act
            var result = await controller.Leer_MPS_CatEstatusVisita();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }
    }
}
