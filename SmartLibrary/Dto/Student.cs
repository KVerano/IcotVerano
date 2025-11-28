namespace SmartLibrary.DTO
{
    public class StudentDto
    {
        public int BorrowLimit { get; private set; } = 3;
        public int StudentId { get; set; }
        public int UserId { get; set; }
    }
}
