using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public string? Name { get; set; }         
        public int Age { get; set; }
        public string? Address { get; set; }      
        public string? Profession { get; set; }

        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }

}
