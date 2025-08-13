using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Core_A01.Models;

internal class Student
{
    [Key]
    public int Id { get; set; }
    [MaxLength(30)]
    [Column(TypeName = "NVarChar")]
    public string FName { get; set; }
    [MaxLength(30)]
    [Column(TypeName = "NVarChar")]
    public string LName { get; set; }
    [Range(18,28)]
    public int Age { get; set; }
    [MaxLength(50)]
    [Column(TypeName = "NVarChar")]
    public string Address { get; set; }
    [Required]
    public int Dep_Id { get; set; } 
}
