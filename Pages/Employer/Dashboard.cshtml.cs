using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proect_1.Data;
using Proect_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proect_1.Pages.Employer
{
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        // Списки для отображения на странице
        public List<User> Applicants { get; set; } = new();
        public List<Vacancy> MyVacancies { get; set; } = new();

        // Метод, который срабатывает при открытии страницы
        public async Task OnGetAsync()
        {
            // 1. Загружаем всех, кто зарегистрировался как соискатель
            Applicants = await _context.Users
                .Where(u => u.Role == "applicant")
                .ToListAsync();

            // 2. Загружаем ВСЕ вакансии из базы (и старые, и новые)
            MyVacancies = await _context.Vacancies
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();
        }

        // МЕТОД 1: Создание новой вакансии
        public async Task<IActionResult> OnPostCreateVacancyAsync(string Title, string Salary, string Description)
        {
            if (string.IsNullOrWhiteSpace(Title)) return RedirectToPage();

            var newVacancy = new Vacancy
            {
                Title = Title,
                Salary = Salary,
                Description = Description,
                CreatedAt = DateTime.Now
            };

            _context.Vacancies.Add(newVacancy);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        // МЕТОД 2: Удаление вакансии
        public async Task<IActionResult> OnPostDeleteVacancyAsync(int vacancyId)
        {
            var vacancy = await _context.Vacancies.FindAsync(vacancyId);
            if (vacancy != null)
            {
                _context.Vacancies.Remove(vacancy);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // МЕТОД 3: Принять соискателя
        public async Task<IActionResult> OnPostAcceptAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.Status = "Принято";
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // МЕТОД 4: Отклонить соискателя
        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.Status = "Отклонено";
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}