using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    // גוף הבקשה ליצירת הזמנה (POST api/Order)
    // ה-attributes נבדקים אוטומטית על ידי [ApiController] לפני שהפעולה רצה
    public class CreateOrder
    {
        [Required]
        public int EventId { get; set; }

        [Required, StringLength(50, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = null!;

        // מספר טלפון ישראלי: מתחיל ב-0, 9-10 ספרות
        [Required, RegularExpression(@"^0\d{8,9}$", ErrorMessage = "מספר טלפון לא תקין")]
        public string Phone { get; set; } = null!;

        // חייב להיות true כדי להזמין מושבי נגישות
        public bool NeedsAccessibility { get; set; }

        // חייב להיות true, אחרת הבקשה נדחית
        [Range(typeof(bool), "true", "true", ErrorMessage = "יש לאשר את התקנון")]
        public bool TermsAccepted { get; set; }

        // מזהי המושבים שנבחרו (לפחות אחד)
        [Required, MinLength(1, ErrorMessage = "יש לבחור לפחות מושב אחד")]
        public List<int> SeatIds { get; set; } = new();
    }
}
