using System;
using System.Collections.Generic;

namespace MIG.DTO
{
    public class MPS_GuardarCalendarizacionLoteDTO
    {
        public int iAnio { get; set; }
        public List<string> fechas { get; set; } = new List<string>();
    }
}
