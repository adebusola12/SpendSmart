using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SpendSmart.Models;
using System.Diagnostics;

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
            var expenses = _context.Expenses
                           .Include(e => e.User)
                           .ToList();
            return View(expenses);
        }

        public IActionResult Expenses()
        {
            var expenses = _context.Expenses
                            .Include(e => e.User)
                            .ToList();

            // Sum all the expense values
            var totalExpenses = expenses.Sum(x => x.Value);

            // Pass totalExpenses to the view using ViewBag
            ViewBag.TotalExpenses = totalExpenses;

            // Always return the expenses list to the view
            return View(expenses ?? new List<Expense>());
        }


        public IActionResult CreateEditExpense(int? id)
        {
            ViewBag.Users = new SelectList(_context.Users, "UserId", "Name");

            if (id != null)
            {
                var expenseInDb = _context.Expenses.SingleOrDefault(e => e.Id == id);
                if (expenseInDb == null)
                {
                    return NotFound();
                }
                return View("CreateEditExpense", expenseInDb);
            }

            return View("CreateEditExpense", new Expense());
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEditExpenseForm(Expense model)
        {
            Console.WriteLine($" POST Triggered: Id={model.Id}, UserId={model.UserId}, Value={model.Value}, Desc={model.Description}");

            // ... [Your existing POST logic is fine here] ...
            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(_context.Users, "UserId", "Name", model.UserId);
                return View("CreateEditExpense", model);
            }

            if (model.UserId == 0)
            {
                ModelState.AddModelError("UserId", "Please select a user.");
                ViewBag.Users = new SelectList(_context.Users, "UserId", "Name", model.UserId);
                return View("CreateEditExpense", model);
            }

            if (model.Id == 0)
            {
                _context.Expenses.Add(model);
                TempData["Success"] = "Expense added successfully!";
            }
            else
            {
                _context.Expenses.Update(model);
                TempData["Success"] = "Expense updated successfully!";
            }

            _context.SaveChanges();
            Console.WriteLine(" Expense Saved Successfully!");
            return RedirectToAction("Expenses");
        }



        public IActionResult DeleteExpense(int id)
        {
            var expenseInDb = _context.Expenses.SingleOrDefault(e => e.Id == id);

            if (expenseInDb != null)
            {
                _context.Expenses.Remove(expenseInDb);
                _context.SaveChanges();
            }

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
