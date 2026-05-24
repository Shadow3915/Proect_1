using Microsoft.EntityFrameworkCore;
using Proect_1.Models;

namespace Proect_1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }  // Эта строка создаёт таблицу Users
        public DbSet<Vacancy> Vacancies { get; set; }
    }
}