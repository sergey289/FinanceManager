using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager.Models
{
    public class Wallet
    {
        public Guid Id { get; init; }
        public string Name { get;set; }
        public CurrencyType Type  { get; }
        public decimal OpeningBalance { get; private set; }
        public List<Transaction> Transactions { get;} = new();

        public Wallet(Guid id, string name, CurrencyType currency)
        {
            Id = id == Guid.Empty ? Guid.NewGuid() : id;
            Name = string.IsNullOrEmpty (name) ? "Кошелек" : name;
            Type = currency;
        }

        public void InitializeBalance(decimal amount)
        {
            if (OpeningBalance != 0)
                throw new InvalidOperationException("Начальный баланс уже установлен.");

            if (amount < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным.");

            OpeningBalance = amount;
        }
    }
}
