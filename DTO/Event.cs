namespace DTO
{
    // הצגה כפי שהיא מוחזרת ללקוח
    public class Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime StartDateTime { get; set; }

        // מחיר בסיס לכרטיס. מחיר המושב הסופי = BasePrice × מכפיל האזור
        public decimal BasePrice { get; set; }

        public string? ImageUrl { get; set; }

        // אפשר להזמין רק להצגות פעילות
        public bool IsActive { get; set; }

        // מושבים פנויים להצגה, בלי מושבי נגישות
        public int AvailableSeats { get; set; }

        // מושבי נגישות פנויים להצגה
        public int AvailableAccessibleSeats { get; set; }

        // המחיר הזול ביותר: BasePrice × מקדם האזור הנמוך ביותר
        public decimal MinPrice { get; set; }
    }
}
