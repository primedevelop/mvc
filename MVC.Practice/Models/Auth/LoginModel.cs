using System.ComponentModel.DataAnnotations;

namespace MVC.Practice.Models.Auth
{
    //public class LoginModel
    //{
    //    [Required(ErrorMessage = "Username is required")]
    //    public string UserName { get; set; }

    //    [Required(ErrorMessage = "Password is required")]
    //    public string Password { get; set; }
    //}

    //public class LoginModel
    //{
    //    public string UserName { get; set; }
    //    public string Password { get; set; }
    //}

    public class LoginModel
    {
        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }
}
