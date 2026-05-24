using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Proect_1.Pages.Employer
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Login { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public IActionResult OnPost()
        {
            // Жёстко заданный логин и пароль
            if (Login == "Sergeev" && Password == "Sergeev")
            {
                // Успешный вход -> редирект на Dashboard
                return RedirectToPage("/Employer/Dashboard");
            }

            Message = "Неверный логин или пароль";
            return Page();
        }
    }
}