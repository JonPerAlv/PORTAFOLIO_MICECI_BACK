using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_AsignacionGuarderias
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public int iSemestre { get; set; }

    public int iAnio { get; set; }

    public int iCveUsuario { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_Usuarios iCveUsuarioNavigation { get; set; } = null!;
}
