using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager.Models
{
    public class Transaction
    {
        public Guid Id { get; init; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; }

        public Transaction(Guid id, DateOnly date, decimal amount, TransactionType type, string description)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException("amount", "Сумма должна быть положительной");

            Id = id == Guid.Empty ? Guid.NewGuid() : id;
            Date = date;
            Amount = amount;
            Type = type;
            Description = description?.Trim() ?? string.Empty;
        }

    }
}
