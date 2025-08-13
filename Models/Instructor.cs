using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Core_A01.Models;

internal class Instructor
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(30)]
    [Column(TypeName = "NVarChar")]
    public string Name { get; set; }
    [MaxLength(50)]
    [Column(TypeName = "NVarChar")]
    public string Address { get; set; }
    [Column(TypeName = "decimal(5,2)")]
    public decimal Bonus { get; set; }
    [Column(TypeName = "decimal(12,2)")]
    public decimal Salary { get; set; }
    [Column(TypeName = "decimal(5,2)")]
    public decimal Hour_Rate { get; set; }
    [Required]
    public int Dep_Id { get; set; } 
}
