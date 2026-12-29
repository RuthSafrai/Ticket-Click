namespace DAL.projections
{
    // תוצאת Projection: הצגה יחד עם נתונים מחושבים עליה.
    // כל השדות מחושבים במסד בשאילתה אחת (Select), ולא בשאילתה נפרדת לכל הצגה.
    // נמצא מחוץ לתיקיית models, כי models נוצרת מחדש ב-Scaffold (Database First)
    public class EventWithAvailability
    {
        public models.Event Event { get; set; } = null!;

        // מושבים רגילים (לא נגישות) שעוד לא נמכרו להצגה
        public int AvailableSeats { get; set; }

        // מושבי נגישות שעוד לא נמכרו להצגה
        public int AvailableAccessibleSeats { get; set; }

        // מחיר הבסיס כפול מקדם האזור הנמוך ביותר
        public decimal MinPrice { get; set; }
    }
}
