using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class UpdateOrder
    {
        // מייל הלקוח, לזיהוי בלבד. חייב להתאים למייל ששמור בהזמנה
        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = null!;

        [Required, StringLength(50, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        [Required, RegularExpression(@"^0\d{8,9}$", ErrorMessage = "מספר טלפון לא תקין")]
        public string Phone { get; set; } = null!;

        public bool NeedsAccessibility { get; set; }

        // רשימת המושבים המלאה אחרי העריכה. אפשר רק להסיר מושבים, לא להוסיף
        [Required, MinLength(1, ErrorMessage = "יש לבחור לפחות מושב אחד")]
        public List<int> SeatIds { get; set; } = new();
    }
}
