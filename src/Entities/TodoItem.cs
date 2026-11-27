using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Your_SpaceName.Data.Your_database_test.Entities;

[Index("OwnerUserId", Name = "IX_TodoItems_OwnerUserId")]
[Index("StatusId", Name = "IX_TodoItems_StatusId")]
public partial class TodoItem
{
    [Key]
    [Column(TypeName = "int(11)")]
    public int Id { get; set; }

    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [Column(TypeName = "tinyint(3) unsigned")]
    public byte StatusId { get; set; }

    [Column(TypeName = "int(11)")]
    public int? OwnerUserId { get; set; }

    public DateOnly? DueDate { get; set; }

    [MaxLength(6)]
    public DateTime CreatedAtUtc { get; set; }

    [MaxLength(6)]
    public DateTime UpdatedAtUtc { get; set; }

    [ForeignKey("OwnerUserId")]
    [InverseProperty("TodoItems")]
    public virtual User? OwnerUser { get; set; }

    [ForeignKey("StatusId")]
    [InverseProperty("TodoItems")]
    public virtual TodoStatus Status { get; set; } = null!;
}
