using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EF_Core_A01.Models;
 [PrimaryKey(nameof(Stud_Id), nameof(Course_Id))]
internal class Stud_Course
{
    public int Stud_Id { get; set; }
    public int Course_Id { get; set; }
    [Required]
    [Range(0, 100)]
    public int Grade { get; set; } 
}
