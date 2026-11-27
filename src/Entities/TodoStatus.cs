using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Your_SpaceName.Data.Your_database_test.Entities;

[Index("Name", Name = "UX_TodoStatuses_Name", IsUnique = true)]
public partial class TodoStatus
{
    [Key]
    [Column(TypeName = "tinyint(3) unsigned")]
    public byte Id { get; set; }

    [StringLength(30)]
    public string Name { get; set; } = null!;

    [InverseProperty("Status")]
    public virtual ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
}
