using System.ComponentModel.DataAnnotations;

namespace MVC.Practice.Models
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string City{ get; set; }

        [Required(ErrorMessage ="Please enter name")]
        public string State { get; set; }
        public int DeprtId{ get; set; }
    }
}
