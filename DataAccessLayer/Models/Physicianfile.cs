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
    public long Id { get; set; }

    [Column("physicianid")]
    public long Physicianid { get; set; }

    [Column("filename")]
    [StringLength(128)]
    public string Filename { get; set; } = null!;

    [Column("createddate", TypeName = "timestamp without time zone")]
    public DateTime Createddate { get; set; }

    [Column("aspnetuserid")]
    public long Aspnetuserid { get; set; }
}
