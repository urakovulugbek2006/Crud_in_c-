using System.ComponentModel.DataAnnotations;
public class CreateCrudRequest
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Surname { get; set; }
    [Required]
    public int Age { get; set; }
}