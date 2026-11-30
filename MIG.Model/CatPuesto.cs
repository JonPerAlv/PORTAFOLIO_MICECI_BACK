using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIG.Model;

[Table("CatPuesto")]
public partial class CatPuesto
{
    [Key]
    public int iCveCatPuesto { get; set; }

    public string cDescPuesto { get; set; } = null!;

    public bool bActivo { get; set; } = true;

    public bool bPuestoCLIC { get; set; } = false;

    public DateTime dFechaRegistro { get; set; }

    public virtual ICollection<PersonalUnidades> PersonalUnidades { get; set; } = new List<PersonalUnidades>();
}
