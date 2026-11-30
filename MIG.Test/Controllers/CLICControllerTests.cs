using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.API.Controllers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using MIG.Utility;

namespace MIG.Test.Controllers
{
    public class CLICControllerTests
    {
        private readonly Mock<ICLICService> _mockService;
        private readonly CLICController _controller;

        public CLICControllerTests()
        {
            _mockService = new Mock<ICLICService>();
            _controller = new CLICController(_mockService.Object);

            // Mock ClaimsPrincipal with session for OOAD 11 and user 100
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("idUsuario", "100"),
                new Claim("Delegacion", "11"),
                new Claim(ClaimTypes.Role, "CLIC_Guarderia")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public async Task PeriodoActivo_ReturnsOk()
        {
            _mockService.Setup(s => s.PeriodoActivo_Leer(It.IsAny<int?>()))
                .ReturnsAsync(new CLIC_PeriodoCapturaDTO { iCvePeriodo = 1, cCodigoPeriodo = "2026-P01" });

            var result = await _controller.PeriodoActivo(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<CLIC_PeriodoCapturaDTO>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal("2026-P01", response.value.cCodigoPeriodo);
        }

        [Fact]
        public async Task PeriodosHistorico_ReturnsOk()
        {
            _mockService.Setup(s => s.PeriodosHistorico_Listar())
                .ReturnsAsync(new List<CLIC_PeriodoCapturaDTO> { new() { iCvePeriodo = 1 }, new() { iCvePeriodo = 2 } });

            var result = await _controller.PeriodosHistorico();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<List<CLIC_PeriodoCapturaDTO>>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal(2, response.value.Count);
        }

        [Fact]
        public async Task CuestionarioEstructura_ReturnsOk()
        {
            _mockService.Setup(s => s.CuestionarioEstructura_Leer(1))
                .ReturnsAsync(new CLIC_CuestionarioVersionDTO { iCveCuestionarioVersion = 1, cVersion = "1.0.0" });

            var result = await _controller.CuestionarioEstructura(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<CLIC_CuestionarioVersionDTO>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal("1.0.0", response.value.cVersion);
        }

        [Fact]
        public async Task GuarderiaPlantilla_ReturnsOk()
        {
            _mockService.Setup(s => s.GuarderiaPlantilla_Leer(1, 10))
                .ReturnsAsync(new CLIC_GuarderiaPlantillaEstatusDTO { iCvePeriodo = 1, iCveUnica = 10, bPlantillaConfirmada = true });

            var result = await _controller.GuarderiaPlantilla(1, 10);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<CLIC_GuarderiaPlantillaEstatusDTO>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value.bPlantillaConfirmada);
        }

        [Fact]
        public async Task ConfirmarPlantilla_ReturnsOk()
        {
            _mockService.Setup(s => s.GuarderiaPlantilla_Confirmar(1, 10, It.IsAny<int>(), It.IsAny<string>()))
                .ReturnsAsync(true);

            var dto = new CLIC_ConfirmarPlantilla_DTO { iCvePeriodo = 1, iCveUnica = 10, cComentarios = "Plantilla completa" };
            var result = await _controller.ConfirmarPlantilla(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<bool>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value);
        }

        [Fact]
        public async Task AnexarPersonal_ReturnsOk()
        {
            _mockService.Setup(s => s.GuarderiaPlantilla_AnexarPersonal(1, 10, 50, "Nuevo ingreso", It.IsAny<int>()))
                .ReturnsAsync(true);

            var dto = new CLIC_AnexarPersonal_DTO { iCvePeriodo = 1, iCveUnica = 10, iCveRegistroPersonalUnidad = 50, cMotivoAnexo = "Nuevo ingreso" };
            var result = await _controller.AnexarPersonal(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<bool>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value);
        }

        [Fact]
        public async Task RegistrarBajaPosterior_ReturnsOk()
        {
            _mockService.Setup(s => s.GuarderiaPlantilla_RegistrarBaja(5, "Renuncia", It.IsAny<int>()))
                .ReturnsAsync(true);

            var dto = new CLIC_RegistrarBajaPosterior_DTO { iCveValidacionDetalle = 5, cMotivoBajaPosterior = "Renuncia" };
            var result = await _controller.RegistrarBajaPosterior(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<bool>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value);
        }

        [Fact]
        public async Task GuardarBorrador_ReturnsOk()
        {
            _mockService.Setup(s => s.Evaluacion_GuardarBorrador(It.IsAny<CLIC_GuardarEvaluacion_DTO>(), It.IsAny<int>()))
                .ReturnsAsync(15);

            var dto = new CLIC_GuardarEvaluacion_DTO { iCvePeriodo = 1, iCveUnica = 10, iCveValidacionDetalle = 5 };
            var result = await _controller.GuardarBorrador(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<int>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal(15, response.value);
        }

        [Fact]
        public async Task FinalizarYEnviar_ReturnsOk()
        {
            _mockService.Setup(s => s.Evaluacion_Finalizar(It.IsAny<CLIC_GuardarEvaluacion_DTO>(), It.IsAny<int>()))
                .ReturnsAsync(42);

            var dto = new CLIC_GuardarEvaluacion_DTO 
            { 
                iCvePeriodo = 1, iCveUnica = 10, iCveValidacionDetalle = 5,
                Respuestas = new List<CLIC_RespuestaItemDTO> { new() { iCveItem = 1, nPuntajeObtenido = 1.00m } }
            };
            var result = await _controller.FinalizarYEnviar(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<int>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal(42, response.value);
        }

        [Fact]
        public async Task CedulaImpresion_ReturnsOk()
        {
            _mockService.Setup(s => s.Evaluacion_CedulaImpresion(15))
                .ReturnsAsync(new CLIC_CedulaImpresionDTO { iCveEvaluacion = 15, cFolio = "CLIC-1-000015", cNombreColaborador = "María Morales" });

            var result = await _controller.CedulaImpresion(15);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<CLIC_CedulaImpresionDTO>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal("CLIC-1-000015", response.value.cFolio);
        }

        [Fact]
        public async Task OOADMonitoreoCumplimiento_UsaDelegacionDeSesion()
        {
            // The claim in context is "11"
            _mockService.Setup(s => s.OOAD_MonitoreoCumplimiento(1, "11"))
                .ReturnsAsync(new CLIC_OOADResumenCumplimientoDTO { cCveDelegacion = "11", iTotalGuarderias = 25 });

            var result = await _controller.OOADMonitoreoCumplimiento(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<CLIC_OOADResumenCumplimientoDTO>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal("11", response.value.cCveDelegacion);
            Assert.Equal(25, response.value.iTotalGuarderias);
        }

        [Fact]
        public async Task NCTableroNacional_ReturnsOk()
        {
            _mockService.Setup(s => s.NC_TableroNacional(1))
                .ReturnsAsync(new CLIC_NCTableroNacionalDTO { iCvePeriodo = 1, iTotalGuarderiasPais = 1380 });

            var result = await _controller.NCTableroNacional(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<CLIC_NCTableroNacionalDTO>>(okResult.Value);
            Assert.True(response.status);
            Assert.Equal(1380, response.value.iTotalGuarderiasPais);
        }

        [Fact]
        public async Task NCDesbloquearEvaluacion_ReturnsOk()
        {
            _mockService.Setup(s => s.NC_DesbloquearEvaluacion(15, It.IsAny<int>(), "Oficio error", "OF-123"))
                .ReturnsAsync(true);

            var dto = new CLIC_DesbloquearEvaluacion_DTO { iCveEvaluacion = 15, cMotivoDesbloqueo = "Oficio error", cOficioSoporte = "OF-123" };
            var result = await _controller.NCDesbloquearEvaluacion(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<bool>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value);
        }

        [Fact]
        public async Task NCCapturaManual_ReturnsOk()
        {
            _mockService.Setup(s => s.NC_CapturaManual(It.IsAny<CLIC_CapturaManualNC_DTO>(), It.IsAny<int>()))
                .ReturnsAsync(true);

            var dto = new CLIC_CapturaManualNC_DTO { cMotivoCapturaManual = "Falla de luz", cOficioRespaldo = "OF-001" };
            var result = await _controller.NCCapturaManual(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<bool>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value);
        }

        [Fact]
        public async Task NCProrrogaPeriodo_ReturnsOk()
        {
            _mockService.Setup(s => s.NC_ProrrogaPeriodo(It.IsAny<CLIC_ProrrogaPeriodo_DTO>(), It.IsAny<int>()))
                .ReturnsAsync(true);

            var dto = new CLIC_ProrrogaPeriodo_DTO { iCvePeriodo = 1, cTipoProrroga = "PRORROGA_CAPTURA", cMotivoJustificacion = "Lluvias" };
            var result = await _controller.NCProrrogaPeriodo(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<Response<bool>>(okResult.Value);
            Assert.True(response.status);
            Assert.True(response.value);
        }
    }
}
