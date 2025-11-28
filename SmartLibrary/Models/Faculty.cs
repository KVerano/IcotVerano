namespace SmartLibrary.Models
{
    public class Faculty : User
    {
        public int BorrowLimit { get; private set; } = 5; // Faculty can borrow more

        public Faculty()
        {
            Type = "Faculty";   // stored in database via discriminator
        }

        //public Faculty() { }
        //public Faculty(string name, string email) : base(name, email) { }

        //public override int BorrowLimit()
        //{
        //    return 5;
        //}
    }
}