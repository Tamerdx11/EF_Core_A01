using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Core_A01.Models;

internal class Course
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(30)]
    [Column(TypeName = "NVarChar")]
    public string Name { get; set; }
    [Required]
    [Range(10, 120)]
    public int Duration { get; set; }
    [MaxLength(200)]
    [Column(TypeName = "NVarChar")]
    public string Description { get; set; }
    [Required]
    public int Top_Id { get; set; }
}
