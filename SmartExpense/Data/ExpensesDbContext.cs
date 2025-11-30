using Microsoft.EntityFrameworkCore;
using SmartExpense.Models;

namespace SmartExpense.Data
{
    public class ExpensesDbContext : DbContext
    {
        public DbSet<Expense> Expenses { get; set; }

        public ExpensesDbContext(DbContextOptions<ExpensesDbContext> options)
            : base(options)
        {
            
        }
    }
}
