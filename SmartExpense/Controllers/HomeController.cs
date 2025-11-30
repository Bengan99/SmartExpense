using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartExpense.Data;
using SmartExpense.Models;

namespace SmartExpense.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ExpensesDbContext _context;

        public HomeController(ILogger<HomeController> logger, ExpensesDbContext context)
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
            var allExpenses = _context.Expenses.ToList();
            var totalExpense = allExpenses.Sum(exp => exp.Value);

            ViewBag.Expenses = totalExpense;
            return View(allExpenses);
        }

        public IActionResult CreateEditExpense(int? id)
        {
            if (id != null)
            {
                // Editing expense
                var expense = _context.Expenses.SingleOrDefault(exp => exp.Id == id);
                return View(expense);
            }

            return View();
        }

        public IActionResult DeleteExpense(int id)
        {
            var expense = _context.Expenses.SingleOrDefault(exp => exp.Id == id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                _context.SaveChanges();
            }
            return RedirectToAction("Expenses");
        }

        public IActionResult CreateEditExpenseForm(Expense model)
        {

            if (model.Id == 0)
            {
                // New expense
                _context.Expenses.Add(model);

            } else
            {
                //Editing expense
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
