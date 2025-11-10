using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string? Name { get; set; }         // 👈 add ?
        public int Age { get; set; }
        public string? Address { get; set; }      // 👈 add ?
        public string? Profession { get; set; }   // 👈 add ?

        public ICollection<Expense>? Expenses { get; set; } // optional
    }

}
