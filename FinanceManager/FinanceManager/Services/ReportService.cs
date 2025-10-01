using FinanceManager.Models;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using static System.Net.Mime.MediaTypeNames;
using Transaction = FinanceManager.Models.Transaction;

namespace FinanceManager.Services
{
    public static class ReportService
    {
        public static List<(TransactionType Type, decimal Total, List<Transaction> Transactions)>
         GroupByTypeForMonth(List<Transaction> transactions,int month)
        {
            var sortedTransactions = transactions
                .Where(t =>  t.Date.Month == month)
                .GroupBy(t => t.Type)
                .Select(g => (
                    Type: g.Key,
                    Total: g.Sum(t => t.Amount),
                    Transactions: g.OrderBy(t => t.Date).ToList()
                ))
                .OrderByDescending(g => g.Total)
                .ToList();

            return sortedTransactions;
        }

        // - 3 самые большие траты за указанный месяц для каждого кошелька, отсортированные по убыванию суммы.
        public static void ShowTop3ExpensesPerWallet(List<Wallet> wallets,int month)
        {
            foreach (var wallet in wallets)
            {

                Console.WriteLine($"Кошелёк: {wallet.Name}\n");

                var topExpenses = wallet.Transactions
                    .Where(t => t.Type == TransactionType.Expense
                    && t.Date.Month == month)
                    .OrderByDescending(t => t.Amount)
                    .Take(3)
                    .ToList();


                if (topExpenses.Count == 0)
                {
                    Console.WriteLine("  Нет расходов в этом месяце.");
                    continue;
                }

                foreach (var t in topExpenses)
                {
                    Console.WriteLine($" {t.Date:yyyy-MM-dd}  {t.Amount,10:F2}  {t.Description}");
                }
            }
        }
    }
}
