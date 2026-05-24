namespace Proect_1.Models
{
    public class Vacancy
    {
        public int Id { get; set; }
        public string Title { get; set; }       // Название (напр. Токарь)
        public string Description { get; set; } // Описание требований
        public string Salary { get; set; }      // Зарплата
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}