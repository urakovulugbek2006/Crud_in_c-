using System.ComponentModel.DataAnnotations;

namespace CrudAPI.Models
{
    public class Crud
    {
        [Key]
        public Guid Id {get; set;}
        public string Name {get; set;}
        public string Surname {get; set;}
        public int Age {get; set;}
        public DateTime CreatedAt {get; set;}
        public DateTime UpdatedAt {get; set;}

        
    }
}