using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_H1.Pages
{
    public class Task3Model : PageModel
    {
        public string Name = "My restaurant";
        public string Description = "It`s the first restourant in my town";
        public int rates = 4;

        public void OnGet()
        {
        }
    }
}
