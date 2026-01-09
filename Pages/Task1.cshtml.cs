using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_H1.Pages
{
    public class Task1Model : PageModel
    {
        public int CurrentDayNumber { get; set; }
        public void OnGet()
        {
            CurrentDayNumber = DateTime.Now.DayOfYear;
        }
    }
}
