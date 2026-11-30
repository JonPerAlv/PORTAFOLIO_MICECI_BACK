using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using MIG.BLL.Servicios;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Model;
using Moq;
using Xunit;

namespace MIG.Test.Services
{
    public class MPSServiceTests
    {
        private readonly Mock<IMPSRepository> _mockRepo;
        private readonly MPSService _service;

        public MPSServiceTests()
        {
            _mockRepo = new Mock<IMPSRepository>();
            var mockMapper = new Mock<IMapper>();
            var mockCal = new Mock<IGenericRepository<MPS_Calendarizacion>>();
            var mockVisita = new Mock<IGenericRepository<MPS_VisitaGuarderia>>();
            var mockVVisitas = new Mock<IGenericRepository<V_MPS_Visitas>>();
            var mockEstatus = new Mock<IGenericRepository<MPS_EstatusCalendarizacion>>();
            var mockTipoResp = new Mock<IGenericRepository<MPS_TipoRespuesta>>();
            var mockResp = new Mock<IGenericRepository<MPS_Respuestas>>();
            var mockHist = new Mock<IGenericRepository<MPS_VisitaHistorial>>();

            _service = new MPSService(
                _mockRepo.Object,
                mockMapper.Object,
                mockCal.Object,
                mockVisita.Object,
                mockVVisitas.Object,
                mockEstatus.Object,
                mockTipoResp.Object,
                mockResp.Object,
                mockHist.Object);
        }

        [Fact]
        public async Task MPS_LeerListaCalendarizacionAnio_ReturnsCalendarList()
        {
            // Arrange
            var list = new List<MPS_CalendarizacionDTO>
            {
                new MPS_CalendarizacionDTO { iAnio = 2026, dFechaCalendario = new DateTime(2026, 1, 15) },
                new MPS_CalendarizacionDTO { iAnio = 2026, dFechaCalendario = new DateTime(2026, 2, 20) }
            };
            _mockRepo.Setup(r => r.MPS_LeerListaCalendarizacionAnio(2026)).ReturnsAsync(list);

            // Act
            var result = await _service.MPS_LeerListaCalendarizacionAnio(2026);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            _mockRepo.Verify(r => r.MPS_LeerListaCalendarizacionAnio(2026), Times.Once);
        }

        [Fact]
        public async Task MPS_GuardarRespuestas_ReturnsTrue_WhenRepoSucceeds()
        {
            // Arrange
            var data = new VSPMPSDatosGuardarDTO
            {
                Cuestionario = new MPS_VisitaGuarderiaDTO
                {
                    iCveVisita = 101,
                    iCveUnica = 50,
                    iCveUsuario = 1,
                    iTotalPapasAsistentes = 5,
                    iTotalMamasAsistentes = 10
                },
                Respuestas = new List<MPS_RespuestasDTO>
                {
                    new MPS_RespuestasDTO { iCveVisita = 101, iCveRegistroPregunta = 1, iRespuesta = 1 }
                },
                bEnvioManual = false
            };
            _mockRepo.Setup(r => r.MPS_GuardarRespuestas(data)).ReturnsAsync(true);

            // Act
            var result = await _service.MPS_GuardarRespuestas(data);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.MPS_GuardarRespuestas(data), Times.Once);
        }

        [Fact]
        public async Task MPS_NoValidadaVisitaGuarderia_PassesDataToRepo()
        {
            // Arrange
            var item = new MPS_VisitaHistorialDTO
            {
                iCveVisita = 200,
                cMotivo = "No se presentó personal",
                iCveUsuario = 10,
                iAnio = 2026
            };
            _mockRepo.Setup(r => r.MPS_NoValidadaVisitaGuarderia(item)).ReturnsAsync(true);

            // Act
            var result = await _service.MPS_NoValidadaVisitaGuarderia(item);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.MPS_NoValidadaVisitaGuarderia(It.Is<MPS_VisitaHistorialDTO>(x => x.iCveVisita == 200 && x.iAnio == 2026)), Times.Once);
        }

        [Fact]
        public async Task MPS_LeerListaEstatusCalendarizacion_ReturnsMappedList()
        {
            // Arrange
            var estatusList = new List<MPS_EstatusCalendarizacionDTO>
            {
                new MPS_EstatusCalendarizacionDTO { iAnio = 2026, bActivo = true }
            };
            _mockRepo.Setup(r => r.MPS_LeerListaEstatusCalendarizacion()).ReturnsAsync(estatusList);

            // Act
            var result = await _service.MPS_LeerListaEstatusCalendarizacion();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.True(result[0].bActivo);
            _mockRepo.Verify(r => r.MPS_LeerListaEstatusCalendarizacion(), Times.Once);
        }

        [Fact]
        public async Task MPS_UpdateEstatusVisitaGuarderia_CallsRepoCorrectly()
        {
            // Arrange
            var item = new MPS_VisitaHistorialDTO
            {
                iCveVisita = 300,
                iCveEstatusVisitaNuevo = 2,
                iCveUsuario = 5,
                iAnio = 2026
            };
            _mockRepo.Setup(r => r.MPS_UpdateEstatusVisitaGuarderia(item)).ReturnsAsync(true);

            // Act
            var result = await _service.MPS_UpdateEstatusVisitaGuarderia(item);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.MPS_UpdateEstatusVisitaGuarderia(item), Times.Once);
        }

        [Fact]
        public async Task MPS_CancelarVisitaGuarderia_CallsRepoCorrectly()
        {
            // Arrange
            var item = new MPS_VisitaHistorialDTO
            {
                iCveVisita = 400,
                cMotivo = "Fuerza mayor",
                iCveUsuario = 2,
                iAnio = 2026
            };
            _mockRepo.Setup(r => r.MPS_CancelarVisitaGuarderia(item)).ReturnsAsync(true);

            // Act
            var result = await _service.MPS_CancelarVisitaGuarderia(item);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.MPS_CancelarVisitaGuarderia(item), Times.Once);
        }

        [Fact]
        public async Task MPS_ReprogramarVisitaGuarderia_CallsRepoCorrectly()
        {
            // Arrange
            var item = new MPS_VisitaHistorialDTO
            {
                iCveVisita = 500,
                dFechaReprogramacion = DateTime.Today.AddDays(7),
                cMotivo = "Solicitud de la guardería",
                iCveUsuario = 3,
                iAnio = 2026
            };
            _mockRepo.Setup(r => r.MPS_ReprogramarVisitaGuarderia(item)).ReturnsAsync(true);

            // Act
            var result = await _service.MPS_ReprogramarVisitaGuarderia(item);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.MPS_ReprogramarVisitaGuarderia(item), Times.Once);
        }

        [Fact]
        public async Task MPS_Cuestionario_Listar_ReturnsListFromRepo()
        {
            // Arrange
            var list = new List<MPS_CuestionarioDTO>
            {
                new MPS_CuestionarioDTO { iCveCuestionario = 1, bActiva = true, dFechaInicia = DateTime.Today }
            };
            _mockRepo.Setup(r => r.MPS_Cuestionario_Listar()).ReturnsAsync(list);

            // Act
            var result = await _service.MPS_Cuestionario_Listar();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(1, result[0].iCveCuestionario);
            _mockRepo.Verify(r => r.MPS_Cuestionario_Listar(), Times.Once);
        }

        [Fact]
        public async Task MPS_Cuestionario_Guardar_CallsRepoAndReturnsId()
        {
            // Arrange
            var item = new MPS_CuestionarioDTO
            {
                dFechaInicia = DateTime.Today,
                bActiva = true,
                bClonar = true,
                iCveCuestionarioOrigen = 1
            };
            _mockRepo.Setup(r => r.MPS_Cuestionario_Guardar(item)).ReturnsAsync(2);

            // Act
            var result = await _service.MPS_Cuestionario_Guardar(item);

            // Assert
            Assert.Equal(2, result);
            _mockRepo.Verify(r => r.MPS_Cuestionario_Guardar(item), Times.Once);
        }

        [Fact]
        public async Task MPS_Cuestionario_AsociarPregunta_CallsRepo()
        {
            // Arrange
            _mockRepo.Setup(r => r.MPS_Cuestionario_AsociarPregunta(1, 10, 1)).ReturnsAsync(true);

            // Act
            var result = await _service.MPS_Cuestionario_AsociarPregunta(1, 10, 1);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.MPS_Cuestionario_AsociarPregunta(1, 10, 1), Times.Once);
        }
    }
}
