namespace SmartLibrary.Models
{
    public class Student : User
    {
        public Student() { }
        public Student(string name, string email) : base(name, email) { }

        public override int BorrowLimit()
        {
            return 3;
        }
    }
}