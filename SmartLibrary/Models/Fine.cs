using System;

namespace SmartLibrary.Models
{
    public class Fine
    {
        public int Id { get; set; }
        public Loan Loan { get; set; }
        public decimal Amount { get; set; }

        public Fine() { }

        public Fine(Loan loan, decimal amount)
        {
            Loan = loan ?? throw new ArgumentNullException(nameof(loan));
            Amount = amount >= 0 ? amount : throw new ArgumentException("Amount cannot be negative.");
        }
    }
}