using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SpendSmart.Models;

namespace SpendSmart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly SpendSmartDbContext _context;

        public HomeController(ILogger<HomeController> logger, SpendSmartDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Expenses()
        {
            var expenses = _context.Expenses.ToList();

            // Sum all the expense values
            var totalExpenses = expenses.Sum(x => x.Value);

            // Pass totalExpenses to the view using ViewBag
            ViewBag.TotalExpenses = totalExpenses;

            // Always return the expenses list to the view
            return View(expenses ?? new List<Expense>());
        }

        public IActionResult CreateEditExpense(int? id)
        {
            if (id != null)
            {
                // Example: load the expense for editing
                var expense = _context.Expenses.FirstOrDefault(e => e.Id == id);
                if (expense == null)
                {
                    return NotFound(); 
                }
                return View(expense); 
            }

            // If id is null, it means "create new expense"
            return View(new Expense());
        }


        public IActionResult DeleteExpense(int id)
        {
            var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);
            _context.Expenses.Remove(expenseInDb);
            _context.SaveChanges();
            return RedirectToAction("Expenses"); 
        }
        public IActionResult CreateEditExpenseForm(Expense model)
        {
            if(model.Id == 0)
            {
                //create
                _context.Expenses.Add(model);

            }else
            {
                //editing
                _context.Expenses.Update(model);
            }

                _context.SaveChanges();

            return RedirectToAction("Expenses");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
