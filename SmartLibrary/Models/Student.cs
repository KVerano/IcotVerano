namespace SmartLibrary.Models
{
    public class Student 
    {
        public int BorrowLimit { get;  set; } = 3;
        public int StudentId { get; set; }  
        public int UserId { get; set; }
    }
}