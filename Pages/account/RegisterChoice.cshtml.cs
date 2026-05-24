using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Proect_1.Pages.account
{
    public class RegisterChoiceModel : PageModel
    {
        [BindProperty]
        public string Role { get; set; }

        public string Message { get; set; }

        public IActionResult OnPost()
        {
            if (Role == "applicant")
            {
                // Соискатель идёт на регистрацию
                return RedirectToPage("/Applicant/Register");
            }
            else if (Role == "employer")
            {
                // Работодатель идёт на страницу логина
                return RedirectToPage("/Employer/Login");
            }

            Message = "Пожалуйста, выберите роль!";
            return Page();
        }
    }
}