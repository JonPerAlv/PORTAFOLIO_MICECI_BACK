using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.BLL.Servicios;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using Moq;
using Xunit;

namespace MIG.Test.Services
{
    public class CLICServiceTests
    {
        private readonly Mock<ICLICRepository> _mockRepo;
        private readonly CLICService _service;

        public CLICServiceTests()
        {
            _mockRepo = new Mock<ICLICRepository>();
            _service = new CLICService(_mockRepo.Object);
        }

        [Fact]
        public async Task PeriodoActivo_Leer_ReturnsPeriodo_WhenExists()
        {
            // Arrange
            var periodo = new CLIC_PeriodoCapturaDTO
            {
                iCvePeriodo = 1,
                cCodigoPeriodo = "2026-S2",
                cNombrePeriodo = "Segundo Semestre 2026",
                dFechaInicio = DateTime.Today,
                dFechaFinCaptura = DateTime.Today.AddDays(30)
            };
            _mockRepo.Setup(r => r.PeriodoActivo_Leer(100)).ReturnsAsync(periodo);

            // Act
            var result = await _service.PeriodoActivo_Leer(100);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("2026-S2", result.cCodigoPeriodo);
            _mockRepo.Verify(r => r.PeriodoActivo_Leer(100), Times.Once);
        }

        [Fact]
        public async Task CuestionarioEstructura_Leer_ReturnsFullTree()
        {
            // Arrange
            var cuestionario = new CLIC_CuestionarioVersionDTO
            {
                iCveCuestionarioVersion = 1,
                cVersion = "V1.0.0",
                cNombre = "Cuestionario Oficial CLIC",
                Bloques = new List<CLIC_BloqueDTO>
                {
                    new CLIC_BloqueDTO
                    {
                        iCveBloque = 1,
                        cNombreBloque = "I. Ambiente de Aprendizaje",
                        APICs = new List<CLIC_APICDTO>
                        {
                            new CLIC_APICDTO
                            {
                                iCveAPIC = 1,
                                cNombreAPIC = "Espacios",
                                Items = new List<CLIC_ItemDTO>
                                {
                                    new CLIC_ItemDTO
                                    {
                                        iCveItem = 1,
                                        cDescripcionItem = "¿El espacio fomenta la autonomía?",
                                        Niveles = new List<CLIC_NivelMadurezDTO>
                                        {
                                            new CLIC_NivelMadurezDTO { iNivel = 1, nPuntaje = 0.33m },
                                            new CLIC_NivelMadurezDTO { iNivel = 2, nPuntaje = 0.66m },
                                            new CLIC_NivelMadurezDTO { iNivel = 3, nPuntaje = 1.00m }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };
            _mockRepo.Setup(r => r.CuestionarioEstructura_Leer(1)).ReturnsAsync(cuestionario);

            // Act
            var result = await _service.CuestionarioEstructura_Leer(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("V1.0.0", result.cVersion);
            Assert.Single(result.Bloques);
            Assert.Single(result.Bloques[0].APICs);
            Assert.Single(result.Bloques[0].APICs[0].Items);
            Assert.Equal(3, result.Bloques[0].APICs[0].Items[0].Niveles.Count);
            Assert.Equal(0.33m, result.Bloques[0].APICs[0].Items[0].Niveles[0].nPuntaje);
            Assert.Equal(1.00m, result.Bloques[0].APICs[0].Items[0].Niveles[2].nPuntaje);
        }

        [Fact]
        public async Task GuarderiaPlantilla_Confirmar_Throws_WhenPeriodoIsZero()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GuarderiaPlantilla_Confirmar(0, 100, 1, "test"));
        }

        [Fact]
        public async Task GuarderiaPlantilla_Confirmar_Success_CallsRepo()
        {
            // Arrange
            _mockRepo.Setup(r => r.GuarderiaPlantilla_Confirmar(1, 100, 5, "Plantilla completa")).ReturnsAsync(true);

            // Act
            var result = await _service.GuarderiaPlantilla_Confirmar(1, 100, 5, "Plantilla completa");

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.GuarderiaPlantilla_Confirmar(1, 100, 5, "Plantilla completa"), Times.Once);
        }

        [Fact]
        public async Task GuarderiaPlantilla_AnexarPersonal_Throws_WhenMotivoEmpty()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GuarderiaPlantilla_AnexarPersonal(1, 100, 50, "   ", 1));
        }

        [Fact]
        public async Task GuarderiaPlantilla_AnexarPersonal_Success_CallsRepo()
        {
            // Arrange
            _mockRepo.Setup(r => r.GuarderiaPlantilla_AnexarPersonal(1, 100, 50, "Nuevo ingreso docente", 1)).ReturnsAsync(true);

            // Act
            var result = await _service.GuarderiaPlantilla_AnexarPersonal(1, 100, 50, "Nuevo ingreso docente", 1);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.GuarderiaPlantilla_AnexarPersonal(1, 100, 50, "Nuevo ingreso docente", 1), Times.Once);
        }

        [Fact]
        public async Task GuarderiaPlantilla_RegistrarBaja_Throws_WhenMotivoEmpty()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GuarderiaPlantilla_RegistrarBaja(10, "", 1));
        }

        [Fact]
        public async Task Evaluacion_GuardarBorrador_Throws_WhenInvalidKeys()
        {
            var dto = new CLIC_GuardarEvaluacion_DTO { iCvePeriodo = 0, iCveValidacionDetalle = 10 };
            await Assert.ThrowsAsync<ArgumentException>(() => _service.Evaluacion_GuardarBorrador(dto, 1));
        }

        [Fact]
        public async Task Evaluacion_Finalizar_Throws_WhenRespuestasEmpty()
        {
            var dto = new CLIC_GuardarEvaluacion_DTO
            {
                iCvePeriodo = 1,
                iCveValidacionDetalle = 10,
                Respuestas = new List<CLIC_RespuestaItemDTO>()
            };
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.Evaluacion_Finalizar(dto, 1));
        }

        [Fact]
        public async Task Evaluacion_Finalizar_Success_CallsRepo()
        {
            var dto = new CLIC_GuardarEvaluacion_DTO
            {
                iCvePeriodo = 1,
                iCveValidacionDetalle = 10,
                bFinalizarYEnviar = true,
                Respuestas = new List<CLIC_RespuestaItemDTO>
                {
                    new CLIC_RespuestaItemDTO { iCveItem = 1, iCveNivelMadurezSeleccionado = 3, nPuntajeObtenido = 1.00m }
                }
            };
            _mockRepo.Setup(r => r.Evaluacion_Finalizar(dto, 1)).ReturnsAsync(42);

            var result = await _service.Evaluacion_Finalizar(dto, 1);

            Assert.Equal(42, result);
            _mockRepo.Verify(r => r.Evaluacion_Finalizar(dto, 1), Times.Once);
        }

        [Fact]
        public async Task OOAD_MonitoreoCumplimiento_Throws_WhenDelegacionEmpty()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _service.OOAD_MonitoreoCumplimiento(1, ""));
        }

        [Fact]
        public async Task OOAD_MonitoreoCumplimiento_Success_CallsRepoForOOAD11()
        {
            var mockResumen = new CLIC_OOADResumenCumplimientoDTO
            {
                iCvePeriodo = 1,
                cCveDelegacion = "11",
                cDelegacion = "Guanajuato",
                iTotalGuarderias = 40,
                iGuarderiasPlantillaConfirmada = 38,
                iTotalPersonalProgramado = 500,
                iTotalCLICsFinalizados = 480,
                nPorcentajeAvanceCaptura = 96.0
            };
            _mockRepo.Setup(r => r.OOAD_MonitoreoCumplimiento(1, "11")).ReturnsAsync(mockResumen);

            var res = await _service.OOAD_MonitoreoCumplimiento(1, "11");

            Assert.NotNull(res);
            Assert.Equal("11", res.cCveDelegacion);
            Assert.Equal(96.0, res.nPorcentajeAvanceCaptura);
            _mockRepo.Verify(r => r.OOAD_MonitoreoCumplimiento(1, "11"), Times.Once);
        }

        [Fact]
        public async Task NC_DesbloquearEvaluacion_Throws_WhenMotivoEmpty()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _service.NC_DesbloquearEvaluacion(1, 10, "  ", null));
        }

        [Fact]
        public async Task NC_DesbloquearEvaluacion_Success_CallsRepo()
        {
            _mockRepo.Setup(r => r.NC_DesbloquearEvaluacion(1, 10, "Oficio de corrección", "OF-1234")).ReturnsAsync(true);

            var res = await _service.NC_DesbloquearEvaluacion(1, 10, "Oficio de corrección", "OF-1234");

            Assert.True(res);
            _mockRepo.Verify(r => r.NC_DesbloquearEvaluacion(1, 10, "Oficio de corrección", "OF-1234"), Times.Once);
        }
    }
}
