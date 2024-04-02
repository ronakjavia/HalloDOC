using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("onboardingfiles")]
public partial class Onboardingfile
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("filename")]
    [StringLength(128)]
    public string Filename { get; set; } = null!;

    [Column("physicianid")]
    public int? Physicianid { get; set; }

    [Column("adminid")]
    public int? Adminid { get; set; }

    [Column("filetype")]
    public int? Filetype { get; set; }

    [ForeignKey("Adminid")]
    [InverseProperty("Onboardingfiles")]
    public virtual Admin? Admin { get; set; }

    [ForeignKey("Filetype")]
    [InverseProperty("Onboardingfiles")]
    public virtual Onboardingfiletype? FiletypeNavigation { get; set; }

    [ForeignKey("Physicianid")]
    [InverseProperty("Onboardingfiles")]
    public virtual Physician? Physician { get; set; }
}
