namespace SmartLibrary.Models
{
    public class Faculty : User
    {
        public Faculty() { }
        public Faculty(string name, string email) : base(name, email) { }

        public override int BorrowLimit()
        {
            return 5;
        }
    }
}