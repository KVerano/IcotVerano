namespace SmartLibrary.DTO
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int UserId { get;  set; }
        public DateTime ReservedDate { get; set; }
        public bool Fulfilled { get; set; } = false;
    }
}