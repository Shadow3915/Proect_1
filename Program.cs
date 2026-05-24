using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Proect_1.Data;
using Proect_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

// Подключение базы (используем относительный путь для надежности)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

builder.Services.AddRazorPages();

var app = builder.Build();

// --- БЛОК АВТО-ЗАПОЛНЕНИЯ БАЗЫ ---
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Принудительно создаем базу, если файла нет
    context.Database.EnsureCreated();

    // Если вакансий нет, добавляем их
    if (!context.Vacancies.Any())
    {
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

        foreach (var t in titles)
        {
            context.Vacancies.Add(new Vacancy
            {
                Title = t,
                Salary = "По результатам собеседования",
                Description = "Работа на ПАО завод «Красное знамя».",
                CreatedAt = DateTime.Now
            });
        }
        context.SaveChanges();
    }
}
// --- КОНЕЦ БЛОКА ---

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
/*
// Твой редирект
app.MapGet("/", context => {
    context.Response.Redirect("/account/RegisterChoice");
    return Task.CompletedTask;
});
*/
app.Run();