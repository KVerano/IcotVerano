using System;

namespace SmartLibrary.DTO
{
    public class LoanDto
    {
        public int BookId { get; set; }
        public int UserId { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
    }
}