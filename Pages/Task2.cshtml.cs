using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_H1.Pages
{
    public class Task2Model : PageModel
    {
        public string Letters = "qwertyuiopasdfghjklzxcvbnm";
        public int index;
        Random _rnd = new Random();
        public void OnGet()
        {
            index = _rnd.Next(0, Letters.Length);
        }
    }
}
