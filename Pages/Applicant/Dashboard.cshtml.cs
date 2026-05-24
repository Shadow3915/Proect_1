using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proect_1.Data;
using Proect_1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proect_1.Pages.Applicant
{
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public User Applicant { get; set; }

        // Добавляем список вакансий, чтобы соискатель мог их видеть в своем кабинете
        public List<Vacancy> AllVacancies { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            // Если ID не передан, пытаемся взять его из сессии или просто редиректим
            if (id == null)
            {
                return RedirectToPage("/Index");
            }

            // Загружаем данные соискателя
            Applicant = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (Applicant == null || Applicant.Role != "applicant")
            {
                return RedirectToPage("/Index");
            }

            // ВАЖНО: Загружаем те самые вакансии, чтобы соискатель видел, куда он может устроиться
            AllVacancies = await _context.Vacancies.ToListAsync();

            return Page();
        }
    }
}