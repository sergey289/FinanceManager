using FinanceManager.Models;
using FinanceManager.Services;

namespace FinanceManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                ShowWalletData(GenerateDemoData());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        private  static List<Wallet> GenerateDemoData()
        {
            // 1 . create wallet
            var w1 = new Wallet(Guid.NewGuid(), "Основной", CurrencyType.RUB);
            w1.InitializeBalance(5000);
            //

            // 2. create transaction
            WalletService.TryAddTransaction(w1, new Transaction(

                id: Guid.NewGuid(),
                date: new DateOnly(2025, 9, 1),
                amount: 30000,
                TransactionType.Income,
                description: "Зарплата"
                ));

                WalletService.TryAddTransaction(w1, new Transaction(

                id: Guid.NewGuid(),
                date: new DateOnly(2025, 9, 3),
                amount: 2500,
                TransactionType.Expense,
                description: "Продукты"
                ));

                  WalletService.TryAddTransaction(w1, new Transaction(
                 id: Guid.NewGuid(),
                 date: new DateOnly(2025, 9, 15),
                 amount: 1200,
                 TransactionType.Expense,
                 description: "Транспорт"
                 ));

                WalletService.TryAddTransaction(w1, new Transaction(
                id: Guid.NewGuid(),
                date: new DateOnly(2025, 9, 1),
                amount: 5000,
                TransactionType.Expense,
                description: "Квартира"
                ));

                 WalletService.TryAddTransaction(w1, new Transaction(
                id: Guid.NewGuid(),
                date: new DateOnly(2025, 9, 28),
                amount: 3000,
                TransactionType.Expense,
                description: "Развлечения "
                ));
            //
            return new List<Wallet> { w1 };
            
        }
        private static void ShowWalletData(List<Wallet> wallets)
        {
            foreach (var w in wallets)
            {
                Console.WriteLine();
                Console.ForegroundColor= ConsoleColor.Yellow;
                Console.WriteLine("Общие данные");
                Console.ResetColor();
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Кошелёк: {w.Name} ({w.Type})");
                Console.WriteLine($"Начальный баланс: {w.OpeningBalance:F2}");
                Console.WriteLine("------------------------------\n");
                Console.WriteLine("Транзакции:");

                foreach (var t in w.Transactions)
                {
                    Console.WriteLine($"  {t.Date:yyyy-MM-dd}  {t.Type,-7}  {t.Amount,10:F2}  {t.Description}");
                }

                Console.WriteLine($"\n");
                Console.WriteLine($"Текущий баланс: {WalletService.GetCurrentBalance(w):F2}");
                Console.WriteLine("------------------------------\n");


                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Данные после сортировки\n");
                Console.ResetColor();
                Console.WriteLine("1)\n");

                var groups = ReportService.GroupByTypeForMonth(w.Transactions, 9);

                foreach (var g in groups)
                {
                    Console.WriteLine($"Тип: {g.Type}, Общая сумма: {g.Total:F2}");
                    foreach (var t in g.Transactions)
                    {
                        Console.WriteLine($"   {t.Date:yyyy-MM-dd}  {t.Amount,10:F2}  {t.Description}");
                    }
                }
            }

            Console.WriteLine("\n");
            Console.WriteLine("2) 3 самые большие траты за указанный месяц\n");
            ReportService.ShowTop3ExpensesPerWallet(wallets, 9);

        }
    }
}
