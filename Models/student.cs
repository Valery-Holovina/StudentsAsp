using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Student
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id{get;set;}
    [Required]
    public string? Name{get;set;}
    [Required]
    [StringLength(255)]

    public string? Email{get;set;}

}