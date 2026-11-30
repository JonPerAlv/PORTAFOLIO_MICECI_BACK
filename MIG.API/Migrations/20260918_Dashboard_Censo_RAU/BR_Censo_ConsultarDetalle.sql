CREATE OR ALTER PROCEDURE [dbo].[BR_Censo_ConsultarDetalle]
    @p_iCveCenso INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.iCveCenso,
        c.iCveUnica,
        c.iCveBroteGuarderia,
        c.iCveTipoPersona,
        tp.cDescTipoPersona,
        c.iCveSala,
        c.iCveTipoManejo,
        c.iCveTipoMuestra,
        c.iAniosAlCenso,
        c.iMesesAlCenso,
        c.iCveRegistroPersona,
        c.cCURP,
        p.cNombre,
        p.cPrimerApellido,
        p.cSegundoApellido,
        (ISNULL(p.cNombre, '') + ' ' + ISNULL(p.cPrimerApellido, '') + ' ' + ISNULL(p.cSegundoApellido, '')) AS cNombreCompleto,
        c.cNSS,
        c.cDescPuesto,
        c.cOtraTipoMuestra,
        c.cResultadoLaboratorio,
        c.cDiagnosticoFinal,
        c.cObservaciones,
        c.dFechaInicioSintomas,
        c.dFechaAtencionMedica,
        c.dFechaMuestra,
        c.dFechaReingresoGuarderia,
        c.dFechaDefuncion,
        c.bTomoMuestra,
        c.bReingresoGuarderia,
        c.bDefuncion,
        c.bHospSecSalIMSS,
        c.cHospSecSalIMSS,
        c.bHospSecSalPriv,
        c.cHospSecSalPriv,
        c.bHospSecSalOtro,
        c.cHospSecSalOtro,
        c.dHospFechaIngreso,
        c.dHospFechaEgreso,
        c.dFechaRegistro,
        c.dFechaUltimaActualizacion,
        c.iCveEstatusCenso,
        c.iCveEstatusCenso AS iCveEstatus,
        c.iCveDiagnosticoUnificado,
        du.cDescripcion AS cDescDiagnosticoUnificado
    FROM dbo.BR_Censo c WITH (NOLOCK)
    LEFT JOIN dbo.Persona p WITH (NOLOCK) ON c.iCveRegistroPersona = p.iCveRegistroPersona
    LEFT JOIN dbo.BR_CatTipoPersona tp WITH (NOLOCK) ON c.iCveTipoPersona = tp.iCveTipoPersona
    LEFT JOIN dbo.BR_CatDiagnosticoUnificado du WITH (NOLOCK) ON c.iCveDiagnosticoUnificado = du.iCveDiagnosticoUnificado
    WHERE c.iCveCenso = @p_iCveCenso;
END
GO
