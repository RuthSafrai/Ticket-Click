namespace DTO
{
    public class Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime StartDateTime { get; set; }

        public decimal BasePrice { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; }

    }
}
