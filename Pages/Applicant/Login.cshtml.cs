using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Proect_1.Data;
using Proect_1.Models;
using System.Linq;

namespace Proect_1.Pages.Applicant
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;

        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string Message { get; set; }

        public class InputModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            // 1. Ищем пользователя в базе по Email и Паролю
            var user = _context.Users.FirstOrDefault(u =>
                u.Email == Input.Email &&
                u.Password == Input.Password &&
                u.Role == "applicant");

            if (user != null)
            {
                // 2. Если нашли — отправляем в личный кабинет, передавая его ID
                return RedirectToPage("/Applicant/Dashboard", new { id = user.Id });
            }

            // 3. Если не нашли — показываем ошибку
            Message = "Неверный Email или пароль";
            return Page();
        }
    }
}