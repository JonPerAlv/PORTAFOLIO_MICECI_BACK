using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_CatalogoCompletoDTO
{
    public string Tipo { get; set; } = null!;

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public string? Orden { get; set; }

    public bool? Activo { get; set; }
}
