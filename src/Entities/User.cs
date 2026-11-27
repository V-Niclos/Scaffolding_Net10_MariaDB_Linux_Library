using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Your_SpaceName.Data.Your_database_test.Entities;

[Index("Email", Name = "UX_Users_Email", IsUnique = true)]
[Index("UserName", Name = "UX_Users_UserName", IsUnique = true)]
public partial class User
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [StringLength(50)]
    public string UserName { get; set; } = null!;

    [StringLength(254)]
    public string Email { get; set; } = null!;

    [StringLength(100)]
    public string DisplayName { get; set; } = null!;

    [Required]
    public bool? IsActive { get; set; }

    [MaxLength(6)]
    public DateTime CreatedAtUtc { get; set; }

    [InverseProperty("OwnerUser")]
    public virtual ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();

    [ForeignKey("UserId")]
    [InverseProperty("Users")]
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
