using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proect_1.Data;
using Proect_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proect_1.Pages.Applicant
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User Input { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? VacancyName { get; set; }

        public string Message { get; set; }

        public List<Vacancy> AvailableVacancies { get; set; } = new List<Vacancy>();

        private async Task LoadVacanciesAsync()
        {
            // Получаем вакансии из БД
            var dbVacancies = await _context.Vacancies.ToListAsync();

            // Статический список завода (надежный вариант)
            var titles = new List<string> {
                "Испытатель деталей и приборов", "Монтажник РЭАиП", "Регулировщик РЭАиП",
                "Слесарь-сборщик ИТМ", "Контролер ОТК", "Токарь", "Шлифовщик",
                "Фрезеровщик", "Гальваник", "Наладчик-оператор обрабатывающих центров",
                "Наладчик станков и манипуляторов с ПУ", "Слесарь МСР", "Окрасчик деталей и приборов",
                "Такелажник", "Мастер", "Ведущий инженер-технолог", "Ведущий инженер-конструктор",
                "Инженер по метрологии", "Инженер по организации и нормированию труда",
                "Инженер-технолог", "Инженер-конструктор", "Инженер-радиоэлектронщик",
                "Слесарь по ремонту автомобилей", "Инженер по подготовке производства"
            };

            var staticVacancies = titles.Select(t => new Vacancy { Title = t, Salary = "По результатам собеседования" }).ToList();

            // Объединяем, исключая дубликаты по названию
            AvailableVacancies = dbVacancies
                .Concat(staticVacancies.Where(s => !dbVacancies.Any(d => d.Title == s.Title)))
                .OrderBy(v => v.Title)
                .ToList();
        }

        public async Task OnGetAsync()
        {
            await LoadVacanciesAsync();

            if (!string.IsNullOrEmpty(VacancyName))
            {
                // Мы создаем объект Input и заполняем ТОЛЬКО Profession
                Input = new User
                {
                    Profession = VacancyName
                };
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadVacanciesAsync();
                return Page();
            }

            var userExists = await _context.Users.AnyAsync(u => u.Email == Input.Email);
            if (userExists)
            {
                Message = "Этот Email уже занят";
                await LoadVacanciesAsync();
                return Page();
            }

            Input.Role = "applicant";
            Input.Status = "На рассмотрении";

            _context.Users.Add(Input);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Applicant/Login");
        }
    }
}