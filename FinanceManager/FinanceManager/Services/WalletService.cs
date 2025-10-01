using FinanceManager.Models;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager.Services
{
    public static class WalletService
    {   
        public static decimal GetCurrentBalance(Wallet wallet)
        {
            //баланс + сумма всех доходов - сумма всех расходов
            var income = wallet.Transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount);
            var expense = wallet.Transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);
            return wallet.OpeningBalance + income - expense;
        }

        public static bool TryAddTransaction(Wallet wallet, Transaction transaction)
        {
            string error = string.Empty;

            if (transaction == null)
            {
                error = "Транзакция не может быть null.";
                return false;
            }

            if (transaction.Type == TransactionType.Expense && transaction.Amount > GetCurrentBalance(wallet))
            {
                error = "Недостаточно средств для расхода.";
                return false;
            }

            wallet.Transactions.Add(transaction);
            error = string.Empty;
            return true;
        }

        ///Месячный доход/расход
        public static (decimal Income, decimal Expense) GetMonthlyTotals(Wallet wallet, int month)
        {
            var income = wallet.Transactions
                .Where(t => t.Type == TransactionType.Income && t.Date.Month == month)
                .Sum(t => t.Amount);

            var expense = wallet.Transactions
                .Where(t => t.Type == TransactionType.Expense && t.Date.Month == month)
                .Sum(t => t.Amount);

            return (income, expense);
        }
    }
}
