using System;

namespace Proect_1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; }
        public string Citizenship { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Profession { get; set; } // Вакансия
        public string Education { get; set; }
        public string Military { get; set; }
        public string Languages { get; set; }
        public string AboutMe { get; set; }
        public string Role { get; set; } = "applicant";
        public string Status { get; set; } = "На рассмотрении";
    }
}