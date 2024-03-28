using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("accounttype")]
public partial class Accounttype
{
    [Key]
    [Column("id")]
    public short Id { get; set; }

    [Column("accounttype")]
    [StringLength(128)]
    public string Accounttype1 { get; set; } = null!;

    [InverseProperty("AccounttypeNavigation")]
    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();

    [InverseProperty("AccounttypeNavigation")]
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
