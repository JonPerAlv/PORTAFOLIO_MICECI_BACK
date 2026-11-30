CREATE OR ALTER PROCEDURE [dbo].[BR_Censo_Actualizar]
    @p_iCveCenso INT,
    @p_iCveRegistroPersona INT = NULL,
    @p_cCURP VARCHAR(18) = NULL,
    @p_iCveTipoPersona INT = NULL,
    @p_iCveSala INT = NULL,
    @p_iCveTipoManejo INT = NULL,
    @p_iCveTipoMuestra INT = NULL,
    @p_iAniosAlCenso INT = NULL,
    @p_iMesesAlCenso INT = NULL,
    @p_cNSS VARCHAR(11) = NULL,
    @p_cDescPuesto VARCHAR(100) = NULL,
    @p_cOtraTipoMuestra VARCHAR(100) = NULL,
    @p_cResultadoLaboratorio VARCHAR(255) = NULL,
    @p_cDiagnosticoFinal VARCHAR(500) = NULL,
    @p_cObservaciones VARCHAR(MAX) = NULL,
    @p_dFechaInicioSintomas DATETIME = NULL,
    @p_dFechaAtencionMedica DATETIME = NULL,
    @p_bTomoMuestra BIT = NULL,
    @p_dFechaMuestra DATETIME = NULL,
    @p_bReingresoGuarderia BIT = NULL,
    @p_dFechaReingresoGuarderia DATETIME = NULL,
    @p_bDefuncion BIT = NULL,
    @p_dFechaDefuncion DATETIME = NULL,
    @p_iCveEstatusCenso INT = NULL,
    @p_iCvePatologia INT = NULL,
    @p_bHospSecSalIMSS BIT = NULL,
    @p_cHospSecSalIMSS VARCHAR(255) = NULL,
    @p_bHospSecSalPriv BIT = NULL,
    @p_cHospSecSalPriv VARCHAR(255) = NULL,
    @p_bHospSecSalOtro BIT = NULL,
    @p_cHospSecSalOtro VARCHAR(255) = NULL,
    @p_dHospFechaIngreso DATETIME = NULL,
    @p_dHospFechaEgreso DATETIME = NULL,
    @p_iCveDiagnosticoUnificado INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @p_iCveEstatusCenso IS NULL OR NOT EXISTS (
        SELECT 1 FROM dbo.BR_CatCensoEstatus WHERE iCveEstatusCenso=@p_iCveEstatusCenso)
        THROW 50001, 'El Estatus Diagnóstico es obligatorio y debe existir en el catálogo.', 1;


    UPDATE dbo.BR_Censo
    SET 
        iCveRegistroPersona = ISNULL(@p_iCveRegistroPersona, iCveRegistroPersona),
        cCURP = ISNULL(@p_cCURP, cCURP),
        iCveTipoPersona = ISNULL(@p_iCveTipoPersona, iCveTipoPersona),
        iCveSala = @p_iCveSala,
        iCveTipoManejo = @p_iCveTipoManejo,
        iCveTipoMuestra = @p_iCveTipoMuestra,
        iAniosAlCenso = @p_iAniosAlCenso,
        iMesesAlCenso = @p_iMesesAlCenso,
        cNSS = @p_cNSS,
        cDescPuesto = @p_cDescPuesto,
        cOtraTipoMuestra = @p_cOtraTipoMuestra,
        cResultadoLaboratorio = @p_cResultadoLaboratorio,
        cDiagnosticoFinal = @p_cDiagnosticoFinal,
        cObservaciones = @p_cObservaciones,
        dFechaInicioSintomas = @p_dFechaInicioSintomas,
        dFechaAtencionMedica = @p_dFechaAtencionMedica,
        bTomoMuestra = ISNULL(@p_bTomoMuestra, 0),
        dFechaMuestra = @p_dFechaMuestra,
        bReingresoGuarderia = ISNULL(@p_bReingresoGuarderia, 0),
        dFechaReingresoGuarderia = @p_dFechaReingresoGuarderia,
        bDefuncion = ISNULL(@p_bDefuncion, 0),
        dFechaDefuncion = @p_dFechaDefuncion,
        iCveEstatusCenso = ISNULL(@p_iCveEstatusCenso, iCveEstatusCenso),
        bHospSecSalIMSS = ISNULL(@p_bHospSecSalIMSS, 0),
        cHospSecSalIMSS = @p_cHospSecSalIMSS,
        bHospSecSalPriv = ISNULL(@p_bHospSecSalPriv, 0),
        cHospSecSalPriv = @p_cHospSecSalPriv,
        bHospSecSalOtro = ISNULL(@p_bHospSecSalOtro, 0),
        cHospSecSalOtro = @p_cHospSecSalOtro,
        dHospFechaIngreso = @p_dHospFechaIngreso,
        dHospFechaEgreso = @p_dHospFechaEgreso,
        iCveDiagnosticoUnificado = @p_iCveDiagnosticoUnificado,
        dFechaUltimaActualizacion = GETDATE()
    WHERE iCveCenso = @p_iCveCenso;
END
GO
