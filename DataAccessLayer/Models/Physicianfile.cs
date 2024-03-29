using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("physicianfiles")]
public partial class Physicianfile
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("physicianid")]
    public int Physicianid { get; set; }

    [Column("filename")]
    [StringLength(128)]
    public string Filename { get; set; } = null!;

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime Createddate { get; set; }

    [Column("aspnetuserid", TypeName = "character varying")]
    public string Aspnetuserid { get; set; } = null!;

    [ForeignKey("Aspnetuserid")]
    [InverseProperty("Physicianfiles")]
    public virtual Aspnetuser Aspnetuser { get; set; } = null!;

    [ForeignKey("Physicianid")]
    [InverseProperty("Physicianfiles")]
    public virtual Physician Physician { get; set; } = null!;
}
