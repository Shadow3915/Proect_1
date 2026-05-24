using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proect_1.Data;
using Proect_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Proect_1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();

        public async Task OnGetAsync()
        {
            // 1. Сначала берем вакансии, которые работодатель реально создал в базе
            var dbVacancies = await _context.Vacancies.ToListAsync();

            // 2. Наш "железный" список завода (на случай пустой базы)
            var titles = new List<string> {
    "Испытатель деталей и приборов", "Монтажник РЭАиП", "Регулировщик РЭАиП",
    "Слесарь-сборщик ИТМ", "Контролер ОТК", "Токарь", "Шлифовщик",
    "Фрезеровщик", "Гальваник", "Наладчик-оператор обрабатывающих центров",
    "Наладчик станков и манипуляторов с ПУ", "Слесарь МСР", "Окрасчик деталей и приборов",
    "Такелажник", "Мастер", "Ведущий инженер-технолог", "Ведущий инженер-конструктор",
    "Инженер по метрологии", "Инженер по организации и нормированию труда",
    "Инженер-технолог", "Инженер-конструктор", "Инженер-радиоэлектронщик",
    "Слесарь по ремонту автомобилей", "Инженер по подготовке производства",
    "Инженер-технолог 1 категории", "Инженер-проектировщик", "Инженер по ремонту",
    "Инженер-сметчик", "Инженер по эксплуатации зданий и сооружений",
    "Инженер по организации эксплуатации и ремонту", "Инженер по качеству 2 категории",
    "Начальник эксплуатационно-рекламационной службы", "Экономист по планированию",
    "Инженер по стандартизации", "Экономист по труду", "Лаборант",
    "Токарь-револьверщик", "Машинист экскаватора", "Слесарь-ремонтник"
};

            var staticVacancies = titles.Select(t => new Vacancy
            {
                Title = t,
                Salary = "По результатам собеседования",
                Description = "Работа на ПАО завод «Красное знамя». Официальное трудоустройство.",
                CreatedAt = DateTime.Now
            }).ToList();

            // 3. ОБЪЕДИНЯЕМ: берем всё из базы + добавляем статику, которой в базе еще нет
            // Это гарантирует, что созданные работодателем вакансии будут в приоритете
            Vacancies = dbVacancies
                .Concat(staticVacancies.Where(s => !dbVacancies.Any(d => d.Title == s.Title)))
                .OrderByDescending(v => v.CreatedAt) // Новые (из базы) будут выше
                .ToList();
        }
    }
}