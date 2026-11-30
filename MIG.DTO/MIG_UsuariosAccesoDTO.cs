using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MIG_UsuariosAccesoDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUsuario { get; set; }

    public DateTime? dFechaUltimoAcceso { get; set; }
}
