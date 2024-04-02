using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("onboardingfiletype")]
public partial class Onboardingfiletype
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [InverseProperty("FiletypeNavigation")]
    public virtual ICollection<Onboardingfile> Onboardingfiles { get; set; } = new List<Onboardingfile>();
}
